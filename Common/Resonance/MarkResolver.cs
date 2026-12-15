using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Resonance
{
	public class MarkResolver : ModSystem
	{
		private static Mark[] itemMarks = Array.Empty<Mark>();
		private static Mark[] projMarks = Array.Empty<Mark>();
		private static readonly Dictionary<int, Mark> CustomItemMarks = new();
		private static readonly Dictionary<int, Mark> CustomProjMarks = new();

		public override void PostSetupContent() {
			itemMarks = new Mark[ItemLoader.ItemCount];
			for (int i = 1; i < itemMarks.Length; i++) {
				if (ContentSamples.ItemsByType.TryGetValue(i, out Item s))
					itemMarks[i] = ClassifyItem(s);
			}
			foreach (var kv in CustomItemMarks) {
				if (kv.Key > 0 && kv.Key < itemMarks.Length) itemMarks[kv.Key] = kv.Value;
			}

			projMarks = new Mark[ProjectileLoader.ProjectileCount];
			for (int i = 1; i < projMarks.Length; i++) {
				if (ContentSamples.ProjectilesByType.TryGetValue(i, out Projectile p))
					projMarks[i] = ClassifyProjectile(p);
			}
			foreach (var kv in CustomProjMarks) {
				if (kv.Key > 0 && kv.Key < projMarks.Length) projMarks[kv.Key] = kv.Value;
			}
		}

		public static void RegisterCustomItem(int itemType, Mark mark) {
			if (itemType <= 0 || mark == Mark.None) return;
			CustomItemMarks[itemType] = mark;
			if (itemType < itemMarks.Length) itemMarks[itemType] = mark;
		}

		public static void RegisterCustomProjectile(int projType, Mark mark) {
			if (projType <= 0 || mark == Mark.None) return;
			CustomProjMarks[projType] = mark;
			if (projType < projMarks.Length) projMarks[projType] = mark;
		}

		public static Mark ResolveItem(Item item) {
			if (item == null || item.type <= 0) return Mark.None;
			if (item.ModItem is IMarkSource src && src.Mark != Mark.None) return src.Mark;
			if (item.type < itemMarks.Length && itemMarks[item.type] != Mark.None) return itemMarks[item.type];
			return ClassifyItem(item);
		}

		public static Mark ResolveProjectile(Projectile proj) {
			if (proj == null || proj.type <= 0) return Mark.None;
			if (proj.ModProjectile is IMarkSource src && src.Mark != Mark.None) return src.Mark;
			if (proj.type < projMarks.Length && projMarks[proj.type] != Mark.None) return projMarks[proj.type];
			return ClassifyProjectile(proj);
		}

		// Quality floor: junk, tools and throwaway consumables never mark, so resonance rewards real weapons.
		public static bool IsEligible(Item item) {
			if (item == null || item.type <= 0) return false;
			if (item.ammo > 0) return true;
			if (item.damage <= 0 || item.accessory || item.pick > 0 || item.axe > 0 || item.hammer > 0 || item.consumable) return false;
			return TierOf(item) > 0;
		}

		// The base rarity: reforging must not buy a stronger resonance.
		public static int TierOf(Item item) =>
			ResonanceTier.Of(ContentSamples.ItemsByType.TryGetValue(item.type, out Item sample) ? sample.rare : item.rare);

		public static HitClass ResolveClass(DamageClass damageType) {
			if (damageType == null) return HitClass.None;
			if (damageType.CountsAsClass(DamageClass.Summon) || damageType.CountsAsClass(DamageClass.SummonMeleeSpeed))
				return HitClass.Summon;
			if (damageType.CountsAsClass(DamageClass.Magic)) return HitClass.Magic;
			if (damageType.CountsAsClass(DamageClass.Ranged)) return HitClass.Ranged;
			if (damageType.CountsAsClass(DamageClass.Melee)) return HitClass.Melee;
			return HitClass.None;
		}

		public static bool IsWhip(Item item) =>
			item != null && (item.DamageType.CountsAsClass(DamageClass.SummonMeleeSpeed)
				|| (item.shoot > 0 && ProjectileID.Sets.IsAWhip[item.shoot]));

		public static ulong SnapshotElementalBuffs(NPC npc) => MarkBuffMap.SnapshotElementalBuffs(npc);
		public static Mark ResolveDebuffDelta(NPC npc, ulong beforeMask) => MarkBuffMap.ResolveDebuffDelta(npc, beforeMask);

		private static Mark ClassifyItem(Item item) {
			if (item.ModItem is IMarkSource src && src.Mark != Mark.None) return src.Mark;
			if (item.ammo > 0) return MarkBuffMap.ClassifyAmmoItem(item);
			if (!IsEligible(item)) return Mark.None;
			if (IsWhip(item)) return Mark.Spore;

			HitClass cls = ResolveClass(item.DamageType);
			Projectile shot = item.shoot > 0 && ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out Projectile p) ? p : null;
			if (cls == HitClass.Summon) return shot != null ? ClassifyProjectile(shot) : Mark.Haunt;
			if (cls == HitClass.Ranged) {
				if (item.useAmmo == AmmoID.Dart || item.consumable) return Mark.Spore;
				if (item.useAmmo == AmmoID.Bullet || item.useAmmo == AmmoID.Rocket || item.useAmmo == AmmoID.Gel || item.useAmmo == AmmoID.Flare)
					return Mark.Static;
				return Mark.Shard;
			}
			if (cls == HitClass.Magic) {
				if (item.channel || item.useTime <= 14) return Mark.Static;
				return shot != null && !shot.tileCollide ? Mark.Void : Mark.Haunt;
			}
			if (cls == HitClass.Melee) {
				if (shot != null && !shot.tileCollide && !shot.minion) return Mark.Void;
				if (shot != null && item.shootSpeed >= 10f && item.useTime <= 20) return Mark.Static;
				return Mark.Shard;
			}
			return Mark.None;
		}

		private static Mark ClassifyProjectile(Projectile proj) {
			if (proj.ModProjectile is IMarkSource src && src.Mark != Mark.None) return src.Mark;
			if (ProjectileID.Sets.IsAWhip[proj.type]) return Mark.Spore;
			if (proj.minion || proj.sentry || ProjectileID.Sets.MinionShot[proj.type] || ProjectileID.Sets.SentryShot[proj.type])
				return Mark.Haunt;
			HitClass cls = ResolveClass(proj.DamageType);
			if (cls == HitClass.Ranged) return proj.extraUpdates > 0 ? Mark.Static : Mark.Shard;
			if (cls == HitClass.Magic) return !proj.tileCollide ? Mark.Void : Mark.Haunt;
			if (cls == HitClass.Melee) return !proj.tileCollide ? Mark.Void : Mark.Shard;
			return cls == HitClass.Summon ? Mark.Haunt : Mark.None;
		}
	}
}

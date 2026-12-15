using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Players;
using Wispbound.Content.Buffs;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Resonance
{
	public partial class ResonanceGlobalNPC : GlobalNPC
	{
		// One aura per enemy: a different mark consumes it.
		public const int MaxSlots = 1;
		internal readonly Mark[] slotMarks = new Mark[MaxSlots];
		internal readonly HitClass[] slotClasses = new HitClass[MaxSlots];
		internal readonly int[] slotTicks = new int[MaxSlots];
		internal readonly int[] slotOwners = new int[MaxSlots];
		public int reactionCooldown;
		public int minionCooldown;
		public Mark lastSameMark;
		public byte sameHits;
		// Strength of the last weapon that marked it; drives how much is drawn.
		internal byte tier;
		internal int rotLifeRegen;
		internal int rotTickDamage;
		internal int armorShredTicks;
		internal int armorShredAmount;
		private ulong preHitBuffs;
		private bool echoPending;
		private int echoTimer;
		private ReactionId echoReaction;
		private HitClass echoClass;
		private int echoConcord;
		private int echoOwner = -1;
		private int echoDamage;

		public override bool InstancePerEntity => true;
		internal bool EchoPending => echoPending;

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) {
			preHitBuffs = MarkResolver.SnapshotElementalBuffs(npc);
			if (armorShredTicks > 0) modifiers.ArmorPenetration += armorShredAmount;
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			preHitBuffs = MarkResolver.SnapshotElementalBuffs(npc);
			if (armorShredTicks > 0) modifiers.ArmorPenetration += armorShredAmount;
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer || !MarkResolver.IsEligible(item)) return;
			Mark debuff = MarkResolver.ResolveDebuffDelta(npc, preHitBuffs);
			Mark baseMark = debuff != Mark.None ? debuff : MarkResolver.ResolveItem(item);
			if (!Main.dedServ && item.ModItem?.Mod == Mod)
				WeaponAudio.PlayImpact(baseMark, npc.Center);
			HitClass cls = MarkResolver.ResolveClass(item.DamageType);
			var rHit = new ResonanceHit {
				Mark = baseMark, HitClass = cls == HitClass.None ? HitClass.Melee : cls,
				Owner = player.whoAmI, Damage = damageDone, IsCrit = hit.Crit, IsCloseMelee = true, ItemType = item.type
			};
			player.GetModPlayer<ResonancePlayer>().PrepareHit(ref rHit, debuff != Mark.None);
			Resonance.SubmitHit(npc, rHit);
		}

		public override void OnHitByProjectile(NPC npc, Projectile proj, NPC.HitInfo hit, int damageDone) {
			if (!proj.friendly || proj.hostile || proj.npcProj || proj.trap) return;
			if ((uint)proj.owner >= Main.maxPlayers || proj.owner != Main.myPlayer) return;

			var gp = proj.GetGlobalProjectile<ResonanceGlobalProjectile>();
			if (gp.Ineligible) return;
			Mark debuff = MarkResolver.ResolveDebuffDelta(npc, preHitBuffs);
			Mark baseMark = debuff != Mark.None ? debuff : gp.Mark;
			if (!Main.dedServ && (proj.ModProjectile?.Mod == Mod
				|| (gp.SourceItemType > 0 && ContentSamples.ItemsByType.TryGetValue(gp.SourceItemType, out Item srcItem) && srcItem.ModItem?.Mod == Mod)))
				WeaponAudio.PlayImpact(baseMark, npc.Center);
			HitClass cls = gp.HitClass != HitClass.None ? gp.HitClass : MarkResolver.ResolveClass(proj.DamageType);
			int ownerIdx = proj.owner;
			Player owner = Main.player[ownerIdx];

			var rHit = new ResonanceHit {
				Mark = baseMark, HitClass = cls, Owner = ownerIdx, Damage = damageDone, IsCrit = hit.Crit,
				IsWhip = gp.IsWhip, IsMinion = gp.IsMinion, ItemType = gp.SourceItemType,
				IsCloseMelee = cls == HitClass.Melee && Vector2.DistanceSquared(npc.Center, owner.Center) <= 128f * 128f
			};
			bool hadOverride = debuff != Mark.None || (gp.SourceItemType > 0 && baseMark != MarkResolver.ResolveItem(ContentSamples.ItemsByType[gp.SourceItemType]));
			// A form strike always applies its own element.
			if (owner.active && proj.ModProjectile is not FormStrike) owner.GetModPlayer<ResonancePlayer>().PrepareHit(ref rHit, hadOverride);
			Resonance.SubmitHit(npc, rHit);
		}

		public void SetMark(Mark mark, HitClass cls, int ticks, int ownerIndex) {
			if (mark == Mark.None) return;
			int replaceIdx = 0;
			for (int i = 0; i < MaxSlots; i++) {
				if (slotMarks[i] == mark) { replaceIdx = i; break; }
				if (slotTicks[i] < slotTicks[replaceIdx]) replaceIdx = i;
			}
			slotMarks[replaceIdx] = mark; slotClasses[replaceIdx] = cls; slotTicks[replaceIdx] = ticks; slotOwners[replaceIdx] = ownerIndex;
		}

		public int CountActiveMarks() {
			int count = 0;
			for (int i = 0; i < MaxSlots; i++) if (slotTicks[i] > 0 && slotMarks[i] != Mark.None) count++;
			return count;
		}

		public bool HasMark(Mark mark) {
			for (int i = 0; i < MaxSlots; i++) if (slotTicks[i] > 0 && slotMarks[i] == mark) return true;
			return false;
		}

		public void ClearSlots() {
			for (int i = 0; i < MaxSlots; i++) { slotMarks[i] = Mark.None; slotClasses[i] = HitClass.None; slotTicks[i] = 0; slotOwners[i] = -1; }
			sameHits = 0; lastSameMark = Mark.None;
		}

		public void ScheduleEcho(ReactionId id, HitClass cls, int concord, int ownerIndex, int damage, int delayTicks) {
			echoPending = true; echoTimer = delayTicks; echoReaction = id; echoClass = cls;
			echoConcord = concord; echoOwner = ownerIndex; echoDamage = damage;
		}

		public void ApplyRotDamage(int reactionDamage) {
			int dps = Math.Max(1, (int)Math.Round(reactionDamage * 0.45f));
			rotLifeRegen = Math.Max(rotLifeRegen, dps * 2);
			rotTickDamage = Math.Max(rotTickDamage, dps);
		}

		public override void PostAI(NPC npc) {
			if (reactionCooldown > 0) reactionCooldown--;
			if (minionCooldown > 0) minionCooldown--;
			if (armorShredTicks > 0 && --armorShredTicks == 0) armorShredAmount = 0;
			for (int i = 0; i < MaxSlots; i++) {
				if (slotTicks[i] > 0 && --slotTicks[i] == 0) {
					if (slotMarks[i] == lastSameMark) sameHits = 0;
					slotMarks[i] = Mark.None; slotClasses[i] = HitClass.None;
				}
			}
			if (echoPending && --echoTimer <= 0) {
				echoPending = false;
				Resonance.TriggerEcho(npc, echoReaction, echoClass, echoConcord, echoOwner, echoDamage);
			}
		}

		public override void UpdateLifeRegen(NPC npc, ref int damage) {
			if (!npc.HasBuff(ModContent.BuffType<RotDebuff>())) { rotLifeRegen = 0; rotTickDamage = 0; return; }
			int regen = rotLifeRegen > 0 ? rotLifeRegen : 24;
			int tickDmg = rotTickDamage > 0 ? rotTickDamage : 12;
			if (npc.lifeRegen > 0) npc.lifeRegen = 0;
			npc.lifeRegen -= regen;
			if (damage < tickDmg) damage = tickDmg;
		}
	}
}

using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Resonance
{
	internal static class MarkBuffMap
	{
		private static readonly (int buffId, Mark mark)[] ElementalBuffs = {
			(BuffID.Frostburn, Mark.Haunt),
			(BuffID.Frostburn2, Mark.Haunt),
			(BuffID.Poisoned, Mark.Spore),
			(BuffID.Venom, Mark.Spore),
			(BuffID.Ichor, Mark.Shard),
			(BuffID.Oiled, Mark.Shard),
			(BuffID.OnFire, Mark.Static),
			(BuffID.OnFire3, Mark.Static),
			(BuffID.Electrified, Mark.Static),
			(BuffID.ShadowFlame, Mark.Void),
			(BuffID.CursedInferno, Mark.Void),
			(BuffID.Confused, Mark.Void),
		};

		public static ulong SnapshotElementalBuffs(NPC npc) {
			ulong mask = 0;
			for (int i = 0; i < ElementalBuffs.Length; i++) {
				if (npc.HasBuff(ElementalBuffs[i].buffId))
					mask |= 1UL << i;
			}
			return mask;
		}

		public static Mark ResolveDebuffDelta(NPC npc, ulong beforeMask) {
			for (int i = 0; i < ElementalBuffs.Length; i++) {
				if ((beforeMask & (1UL << i)) == 0 && npc.HasBuff(ElementalBuffs[i].buffId))
					return ElementalBuffs[i].mark;
			}
			return Mark.None;
		}

		public static Mark ClassifyAmmoItem(Item item) {
			return item.type switch {
				ItemID.FrostburnArrow => Mark.Haunt,
				ItemID.VenomArrow or ItemID.VenomBullet or ItemID.PoisonDart => Mark.Spore,
				ItemID.IchorArrow or ItemID.IchorBullet or ItemID.IchorDart => Mark.Shard,
				ItemID.HellfireArrow or ItemID.ExplodingBullet or ItemID.MeteorShot => Mark.Static,
				ItemID.CursedArrow or ItemID.CursedBullet or ItemID.CursedDart => Mark.Void,
				_ => item.ammo == AmmoID.Dart ? Mark.Spore : Mark.None
			};
		}
	}
}

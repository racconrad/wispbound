using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Resonance
{
	public static partial class ReactionEffects
	{
		// Each reaction leaves its own kind of damage over time, named after the elements that made it.
		private static int[] BuffsOf(ReactionId id) => id switch {
			ReactionId.BloomSpirit => new[] { BuffID.OnFire, BuffID.Poisoned },
			ReactionId.PhantomPrism => new[] { BuffID.OnFire, BuffID.Frostburn },
			ReactionId.GhostLightning => new[] { BuffID.OnFire, BuffID.Electrified },
			ReactionId.SoulRend => new[] { BuffID.CursedInferno },
			ReactionId.SporeShatter => new[] { BuffID.Frostburn },
			ReactionId.OvergrowthBurst => new[] { BuffID.Venom, BuffID.Electrified },
			ReactionId.PrismStorm => new[] { BuffID.Frostburn, BuffID.Electrified },
			ReactionId.GravityCollapse => new[] { BuffID.Frostburn, BuffID.ShadowFlame },
			ReactionId.Maelstrom => new[] { BuffID.Electrified, BuffID.ShadowFlame },
			_ => System.Array.Empty<int>()
		};

		private static void Taint(NPC primary, ReactionId id, float rMult) {
			int[] buffs = BuffsOf(id);
			if (buffs.Length == 0) return;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc != primary && !Nearby(npc, primary.Center, rMult * 0.7f)) continue;
				foreach (int buff in buffs)
					npc.AddBuff(buff, 240);
			}
		}
	}
}

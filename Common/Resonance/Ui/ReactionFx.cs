using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Resonance.Ui
{
	// Runs each reaction as particles over its first second. Fixed pool: the oldest slot is reused.
	public class ReactionFx : ModSystem
	{
		private struct Effect
		{
			public Vector2 Center;
			public ReactionId Id;
			public int Age, Tier;
		}

		private const int Life = 64;
		private static readonly Effect[] Effects = new Effect[12];
		private static int next;

		public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

		public static void Add(Vector2 center, ReactionId id, int tier) {
			if (Main.dedServ) return;
			Effects[next] = new Effect { Center = center, Id = id, Tier = tier };
			next = (next + 1) % Effects.Length;
		}

		public override void OnWorldUnload() => System.Array.Clear(Effects);

		public override void PostUpdateEverything() {
			for (int i = 0; i < Effects.Length; i++) {
				if (Effects[i].Id == ReactionId.None) continue;
				ReactionParticles.Step(Effects[i].Center, Effects[i].Id, Effects[i].Age, Effects[i].Tier);
				if (++Effects[i].Age >= Life) Effects[i].Id = ReactionId.None;
			}
		}
	}
}

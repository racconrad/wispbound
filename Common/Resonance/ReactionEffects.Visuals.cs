using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance.Ui;

namespace Wispbound.Common.Resonance
{
	public static partial class ReactionEffects
	{
		private static void Celebrate(NPC npc, ReactionId id, ClassFinisher finisher, Color color, int concordClasses, int owner,
			int[] chainTargets, int tier) {
			if (Main.netMode == NetmodeID.Server) return;
			PlayVisualsLocal(npc.Center, id, finisher, color, concordClasses, owner, chainTargets, tier);
		}

		public static void PlayVisualsLocal(Vector2 center, ReactionId id, ClassFinisher finisher, Color color,
			int concordClasses, int owner, int[] chainTargets, int tier) {
			SoundEngine.PlaySound(SoundFor(id), center);
			if (concordClasses >= 2) ResonanceVisualSystem.AddRing(center, color, 90f * ResonanceTier.Reach(tier), true);

			ReactionFx.Add(center, id, tier);

			ReactionSpawn.Play(center, id, color, DustForReaction(id), tier);

			for (int i = 1; i < chainTargets.Length; i++) {
				NPC a = Main.npc[chainTargets[i - 1]], b = Main.npc[chainTargets[i]];
				if (a.active && b.active) ResonanceVisualSystem.AddArc(a.Center, b.Center, color);
			}

			if (owner != Main.myPlayer || !Main.LocalPlayer.active) return;
			ResonanceHints.FirstReaction(id);
			Main.LocalPlayer.GetModPlayer<ResonancePlayer>().TryMarkDiscovered(id);
		}

		private static int DustForReaction(ReactionId id) => id switch {
			ReactionId.BloomSpirit => DustID.DungeonSpirit,
			ReactionId.PhantomPrism => DustID.CrystalPulse,
			ReactionId.GhostLightning or ReactionId.PrismStorm => DustID.Electric,
			ReactionId.SporeShatter or ReactionId.OvergrowthBurst => DustID.JungleSpore,
			ReactionId.SoulRend or ReactionId.Rot or ReactionId.GravityCollapse => DustID.Shadowflame,
			_ => DustID.MagicMirror
		};

		private static SoundStyle SoundFor(ReactionId id) => id switch {
			ReactionId.BloomSpirit => SoundID.Item8 with { Pitch = 0.25f },
			ReactionId.PhantomPrism => SoundID.Item27 with { Pitch = 0.15f },
			ReactionId.GhostLightning => SoundID.Item93 with { PitchVariance = 0.15f },
			ReactionId.SoulRend => SoundID.Item71 with { Pitch = -0.2f },
			ReactionId.SporeShatter => SoundID.Item14 with { Pitch = 0.35f, Volume = 0.7f },
			ReactionId.OvergrowthBurst => SoundID.Item74 with { Pitch = 0.1f },
			ReactionId.Rot => SoundID.Item20 with { Pitch = -0.35f },
			ReactionId.PrismStorm => SoundID.Item122 with { Pitch = 0.2f },
			ReactionId.GravityCollapse => SoundID.Item9 with { Pitch = -0.4f },
			ReactionId.Maelstrom => SoundID.Item103 with { Pitch = -0.15f },
			_ => SoundID.Item4 with { Pitch = 0.3f }
		};
	}
}

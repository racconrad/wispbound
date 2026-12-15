using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Resonance
{
	// The dust each reaction throws when it lands: every one moves differently, so they read apart without colour.
	internal static class ReactionSpawn
	{
		public static void Play(Vector2 center, ReactionId id, Color color, int dust, int tier) {
			int count = (int)System.Math.Round(14 * ResonanceTier.Effects(tier));
			float reach = ResonanceTier.Reach(tier);
			for (int i = 0; i < count; i++) {
				float f = i / (float)count, a = f * MathHelper.TwoPi;
				Vector2 at = center, vel = Vector2.Zero;
				bool gravity = false;
				switch (id) {
					case ReactionId.BloomSpirit: at += new Vector2(Main.rand.NextFloat(-20f, 20f), 12f); vel = new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(2f, 4.5f)); break;
					case ReactionId.PhantomPrism: vel = (i % 4 * MathHelper.PiOver2 + MathHelper.PiOver4).ToRotationVector2() * Main.rand.NextFloat(3f, 8f); break;
					case ReactionId.GhostLightning: at += new Vector2(Main.rand.NextFloat(-30f, 30f), -150f); vel = new Vector2(0f, 11f); break;
					case ReactionId.SoulRend: at += new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1f, 1f)) * 12f; vel = new Vector2(i % 2 == 0 ? 5f : -5f, i % 2 == 0 ? -4f : 4f) * Main.rand.NextFloat(0.5f, 1f); break;
					case ReactionId.SporeShatter: vel = new Vector2(Main.rand.NextFloat(-3f, 3f), -Main.rand.NextFloat(3f, 6f)); gravity = true; break;
					case ReactionId.OvergrowthBurst: at += new Vector2(Main.rand.NextFloat(-8f, 8f), 20f - f * 150f); vel = new Vector2(Main.rand.NextFloat(-1f, 1f), -1f); break;
					case ReactionId.Rot: at += new Vector2(Main.rand.NextFloat(-40f, 40f), Main.rand.NextFloat(-10f, 10f)); vel = new Vector2(0f, Main.rand.NextFloat(1.5f, 4f)); gravity = true; break;
					case ReactionId.PrismStorm: at += new Vector2((i % 3 - 1) * 70f, -200f); vel = new Vector2(0f, 10f); break;
					case ReactionId.GravityCollapse: at += a.ToRotationVector2() * 150f; vel = -a.ToRotationVector2() * Main.rand.NextFloat(5f, 9f); break;
					case ReactionId.Maelstrom: at += a.ToRotationVector2() * 30f; vel = a.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 6f; break;
					default: at += a.ToRotationVector2() * 18f; vel = a.ToRotationVector2() * 3f; break;
				}
				Dust d = Dust.NewDustPerfect(center + (at - center) * reach, dust, vel * reach, 0, color, 1.1f * reach);
				d.noGravity = !gravity;
			}
		}
	}
}

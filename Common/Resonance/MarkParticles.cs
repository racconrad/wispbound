using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Resonance
{
	// A mark is shown only by the way particles move on the target, so every element reads differently:
	// wisps rise, spores puff and sink, crystals glint, sparks jitter and the void pulls inward.
	internal static class MarkParticles
	{
		public static void Tick(NPC npc, Mark mark, int ticks) {
			Vector2 c = npc.Center;
			Vector2 half = Vector2.Clamp(npc.Size * 0.5f, new Vector2(14f), new Vector2(90f));
			float reach = System.Math.Max(half.X, half.Y);
			Color color = Resonance.ColorFor(mark);
			int max = Resonance.MarkDurationTicks, melee = (int)(max * 1.5f);
			bool arrive = ticks >= max - 2 && ticks <= max || ticks >= melee - 2 && ticks <= melee;
			bool leave = ticks == 30;
			int t = (int)Main.GameUpdateCount;
			switch (mark) {
				case Mark.Haunt:
					if (t % 5 == 0 || arrive || leave)
						for (int i = 0; i < (arrive || leave ? 6 : 1); i++)
							new GlowParticle(c + Spread(half, 0.6f), new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), leave ? -2.6f : -Main.rand.NextFloat(1.1f, 1.8f)),
								color, 0.6f, 30, 0.96f, -0.015f).Emit();
					break;
				case Mark.Spore:
					if (t % 7 == 0)
						new SmokeParticle(c + Spread(half, 0.8f), new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(0.2f, 0.7f)), color, 0.4f, 1.1f, 40, 0.97f, -0.01f).Emit();
					if (t % 5 == 0 || leave)
						new GlowParticle(c + Spread(half, 1f), new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), leave ? 0.5f : -0.5f), color, 0.4f, 30, 0.98f, leave ? 0.08f : 0f).Emit();
					if (arrive)
						for (int i = 0; i < 8; i++)
							new SmokeParticle(c, Main.rand.NextVector2CircularEdge(1.6f, 1.6f), color, 0.4f, 1.2f, 30, 0.95f, 0f).Emit();
					break;
				case Mark.Shard:
					if (t % 6 == 0)
						new ShardParticle(c + Main.rand.NextVector2CircularEdge(1f, 1f) * reach * Main.rand.NextFloat(0.9f, 1.1f), Vector2.Zero, color, 0.55f, 14, 1f, 0f).Emit();
					if (arrive || leave)
						for (int i = 0; i < 6; i++) {
							Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
							new ShardParticle(c + (arrive ? dir * 90f : Vector2.Zero), arrive ? -dir * 6f : dir * 5f, color, 0.7f, 14, 1f, 0f).Emit();
						}
					break;
				case Mark.Static:
					if (t % 3 == 0)
						new SparkParticle(c + Spread(half, 1f), Main.rand.NextVector2Circular(2f, 2f), color, 0.8f, 8).Emit();
					if (arrive || leave)
						for (int i = 0; i < 6; i++)
							new SparkParticle(c, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 6f), color, 0.9f, 10).Emit();
					break;
				case Mark.Void:
					if (t % 4 == 0) {
						Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
						new GlowParticle(c + dir * (reach + 40f), -dir * 2.2f, color, 0.6f, 20, 0.98f).Emit();
					}
					if (arrive) new RingParticle(c, color, reach + 50f, 6f, 16).Emit();
					if (leave) new RingParticle(c, color, 6f, reach + 50f, 16).Emit();
					break;
			}
		}

		private static Vector2 Spread(Vector2 half, float scale) =>
			new(Main.rand.NextFloat(-half.X, half.X) * scale, Main.rand.NextFloat(-half.Y, half.Y) * scale);
	}
}

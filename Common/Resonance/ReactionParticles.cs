using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Resonance
{
	// Each reaction is a short run of particles with its own motion and shape; nothing is drawn as an icon or text.
	internal static class ReactionParticles
	{
		private static float R(float range) => Main.rand.NextFloat(-range, range);
		private static Vector2 centre;
		private static float share = 1f, reach = 1f;

		private static Vector2 At(Vector2 at) => centre + (at - centre) * reach;
		// Big flashes always show; the rest thins out with the share of effects.
		private static bool Keep(float size) => size >= 1.5f || Main.rand.NextFloat() < share;

		private static void Glow(Vector2 at, Vector2 v, Color c, float s, int life, float drag = 0.94f, float g = 0f) {
			if (Keep(s)) new GlowParticle(At(at), v * reach, c, s * reach, life, drag, g).Emit();
		}

		private static void Spark(Vector2 at, Vector2 v, Color c, float s, int life) {
			if (Keep(s)) new SparkParticle(At(at), v * reach, c, s * reach, life).Emit();
		}

		private static void Shard(Vector2 at, Vector2 v, Color c, float s, int life, float drag = 0.95f) {
			if (Keep(s)) new ShardParticle(At(at), v * reach, c, s * reach, life, drag, 0f).Emit();
		}

		private static void Puff(Vector2 at, Vector2 v, Color c, float from, float to, int life, float g = -0.02f, bool add = false) {
			if (Keep(from)) new SmokeParticle(At(at), v * reach, c, from * reach, to * reach, life, 0.95f, g, add).Emit();
		}

		private static void Ring(Vector2 at, Color c, float from, float to, int life) => new RingParticle(At(at), c, from * reach, to * reach, life).Emit();

		public static void Step(Vector2 c, ReactionId id, int age, int tier) {
			(centre, share, reach) = (c, ResonanceTier.Effects(tier), ResonanceTier.Reach(tier));
			Span<Mark> marks = stackalloc Mark[2];
			int count = ReactionCatalog.Ingredients(id, marks);
			Color a = count > 0 ? Resonance.ColorFor(marks[0]) : Color.White, b = count > 1 ? Resonance.ColorFor(marks[1]) : a;
			Color col = ReactionCatalog.ColorFor(id);
			switch (id) {
				case ReactionId.BloomSpirit:
					// A sprout of green puffs grows up from the ground and releases wisps.
					if (age <= 6) Puff(c + new Vector2(R(14f), 18f), new Vector2(R(0.6f), -Main.rand.NextFloat(0.8f, 1.4f)), b, 0.5f, 1.3f, 36);
					if (age is >= 2 and <= 40 && age % 2 == 0) Glow(c + new Vector2(R(16f), 20f), new Vector2(R(0.4f), -Main.rand.NextFloat(2f, 3f)), b, 0.45f, 30, 0.96f);
					if (age is >= 20 and <= 50 && age % 4 == 0) Puff(c + new Vector2(R(30f), 10f), new Vector2(MathF.Sin(age * 0.4f) * 0.6f, -1.2f), a, 0.3f, 0.9f, 38, -0.01f, true);
					break;
				case ReactionId.PhantomPrism:
					// A flash, then crystals fly out along a cross, leaving sparks behind.
					if (age == 0) Glow(c, Vector2.Zero, Color.White, 2.2f, 8);
					for (int i = 0; i < 4; i++) {
						Vector2 dir = (i * MathHelper.PiOver2 + MathHelper.PiOver4).ToRotationVector2();
						if (age == 3)
							for (int j = 0; j < 3; j++) Shard(c, dir * Main.rand.NextFloat(5f, 9f), col, 0.9f, 28);
						if (age is >= 4 and <= 22 && age % 2 == 0) Spark(c + dir * (age - 3) * 6f, Vector2.Zero, b, 0.8f, 8);
					}
					break;
				case ReactionId.GhostLightning:
					// A bolt of sparks drops from the sky onto the target and ghosts flicker beside it.
					if (age <= 8)
						for (int k = 0; k < 5; k++) Spark(c + new Vector2(MathF.Sin(k * 7f + age) * 10f, -Main.rand.NextFloat(0f, 260f)), Vector2.Zero, col, 1f, 6);
					if (age == 9) {
						Glow(c, Vector2.Zero, Color.White, 2f, 8);
						for (int k = 0; k < 10; k++) Spark(c, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 7f), col, 1f, 12);
					}
					if (age is >= 12 and <= 40 && age % 4 == 0) {
						Puff(c + new Vector2(-50f, -10f), new Vector2(0f, -0.6f), a, 0.3f, 0.9f, 20, 0f, true);
						Puff(c + new Vector2(50f, -10f), new Vector2(0f, -0.6f), a, 0.3f, 0.9f, 20, 0f, true);
					}
					break;
				case ReactionId.SoulRend: {
					// A cut of sparks opens across the target and dark smoke slides apart along it.
					Vector2 cut = new(-0.52f, 0.85f), side = new(0.85f, 0.52f);
					if (age <= 10)
						for (int k = 0; k < 3; k++) Spark(c - cut * 150f + cut * 300f * (age / 10f) + new Vector2(R(3f), R(3f)), cut * 4f, col, 1.1f, 10);
					if (age == 11)
						for (int k = 0; k < 12; k++) Puff(c + cut * R(150f), side * (k % 2 == 0 ? 1f : -1f) * Main.rand.NextFloat(1f, 2.5f), b, 0.5f, 1.4f, 30, 0f);
					if (age is >= 12 and <= 40 && age % 2 == 0)
						Puff(c + cut * R(150f), side * (age % 4 == 0 ? 1f : -1f) * 2f, b, 0.4f, 1.2f, 26, 0f);
					break;
				}
				case ReactionId.SporeShatter:
					// The crystal bursts and spores fall like rain.
					if (age == 0) {
						for (int k = 0; k < 10; k++) Puff(c, Main.rand.NextVector2CircularEdge(2.2f, 2.2f), a, 0.5f, 1.5f, 30, 0f);
						for (int k = 0; k < 6; k++) Shard(c, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 7f), b, 0.8f, 26);
					}
					if (age is >= 2 and <= 40)
						for (int k = 0; k < 2; k++) Glow(c + new Vector2(R(80f), -40f + R(20f)), new Vector2(R(0.4f), 0f), a, 0.5f, 36, 0.98f, 0.07f);
					break;
				case ReactionId.OvergrowthBurst:
					// A column of green shoots up, crackling with yellow sparks.
					if (age <= 40) {
						float y = 20f - age * 3.6f;
						Glow(c + new Vector2(MathF.Sin(age * 0.8f) * 8f, y), new Vector2(0f, -0.5f), a, 0.7f, 24, 0.96f);
						if (age % 3 == 0) Spark(c + new Vector2(R(14f), y + R(20f)), Main.rand.NextVector2Circular(2f, 2f), b, 0.9f, 10);
						if (age % 8 == 0) Puff(c + new Vector2(0f, y), new Vector2(0f, -1f), a, 0.5f, 1.4f, 40);
					}
					break;
				case ReactionId.Rot:
					// Dark smoke sags and drips, then spreads in a low puddle.
					if (age <= 40 && age % 2 == 0) Puff(c + new Vector2(R(20f), R(10f)), new Vector2(R(0.3f), 0.5f), new Color(40, 20, 60), 0.6f, 1.6f, 40, 0.03f);
					if (age is >= 4 and <= 44 && age % 3 == 0) Glow(c + new Vector2(R(34f), R(4f)), new Vector2(0f, 0.5f), a, 0.45f, 26, 0.98f, 0.12f);
					if (age is >= 16 and <= 50 && age % 3 == 0) Puff(c + new Vector2(0f, 40f), new Vector2(Main.rand.NextBool() ? 2f : -2f, 0f), b, 0.4f, 1.2f, 30, 0f);
					break;
				case ReactionId.PrismStorm:
					// Three columns of crystals drop from the sky one after another and spark where they land.
					for (int i = 0; i < 3; i++) {
						int start = i * 8;
						Vector2 column = c + new Vector2((i - 1) * 70f + R(6f), 0f);
						if (age >= start && age < start + 12) {
							Shard(column + new Vector2(0f, -250f + (age - start) * 20f), new Vector2(0f, 16f), a, 0.9f, 14, 1f);
							Spark(column + new Vector2(0f, -250f + (age - start) * 20f), Vector2.Zero, b, 0.9f, 6);
						}
						if (age == start + 12) {
							Glow(column, Vector2.Zero, b, 1.6f, 8);
							for (int k = 0; k < 6; k++) Spark(column, new Vector2(R(5f), -Main.rand.NextFloat(2f, 7f)), b, 0.9f, 14);
						}
					}
					if (age is >= 36 and <= 52 && age % 4 == 0) Spark(c + new Vector2(R(70f), R(10f)), Main.rand.NextVector2Circular(2f, 2f), b, 0.9f, 8);
					break;
				case ReactionId.GravityCollapse:
					// Motes are dragged in from all sides, faster and faster, and burst out when they meet.
					if (age <= 38)
						for (int k = 0; k < 2; k++) {
							Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
							float radius = Main.rand.NextFloat(120f, 150f), speed = 3f + age * 0.12f;
							Glow(c + dir * radius, -dir * speed, a, 0.6f, (int)(radius / speed) + 1, 1f);
						}
					if (age == 40) {
						Glow(c, Vector2.Zero, Color.White, 3f, 10);
						Ring(c, b, 6f, 150f, 18);
						for (int k = 0; k < 8; k++) Shard(c, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(6f, 9f), a, 0.9f, 24);
					}
					break;
				case ReactionId.Maelstrom:
					// Six arms of sparks sweep out from the centre, turning as they grow.
					if (age <= 44)
						for (int i = 0; i < 6; i++) {
							Vector2 dir = (i * MathHelper.Pi / 3f + age * 0.35f).ToRotationVector2();
							Vector2 at = c + dir * (8f + age * 2.4f), vel = dir.RotatedBy(MathHelper.PiOver2) * 3f;
							Glow(at, vel, b, 0.5f, 14);
							if (i % 2 == 0) Spark(at, vel * 0.5f, a, 0.7f, 8);
						}
					break;
				default:
					// Resonant Surge: two clean pulses and a crown of crystals.
					if (age == 0) {
						Ring(c, Color.White, 8f, 110f, 20);
						for (int k = 0; k < 8; k++) Shard(c, (k * MathHelper.PiOver4).ToRotationVector2() * 5f, col, 0.8f, 22);
					}
					if (age == 8) Ring(c, col, 8f, 90f, 18);
					if (age is >= 2 and <= 20 && age % 2 == 0) Glow(c + Main.rand.NextVector2Circular(20f, 20f), Main.rand.NextVector2CircularEdge(1f, 1f) * 3f, Color.White, 0.6f, 18);
					break;
			}
		}
	}
}

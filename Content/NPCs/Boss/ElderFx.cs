using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Boss
{
	// The Lanternist's fire. The body of it is real Terraria torch dust (blue in phase 1, violet in phase 2), which
	// flickers and lights the way vanilla fire does; the shared particle pool is small, so it only gets the flashes.
	internal static class ElderFx
	{
		public static bool SecondPhase() {
			int index = NPC.FindFirstNPC(ModContent.NPCType<ElderWisp>());
			return index >= 0 && Main.npc[index].ai[0] == 1f;
		}

		public static Color Fire(bool second) => second ? BossColors.ElderViolet : BossColors.ElderTeal;

		// Opacity of every shadow puff of the fight, low enough to read the sprites behind it.
		public const float Shade = 0.4f;

		// Tongues of fire at a point, each with its own drift; `lift` makes them climb like flame does.
		public static void Burn(Vector2 at, Vector2 velocity, bool second, float scale = 1.7f, int count = 1, float spread = 8f, float lift = 0.8f) {
			if (!VfxArt.Visible(at, 200f)) return;
			// Ghost fire is rising circles of light, not stretched torch dust.
			WispFlame.Emit(at, velocity - new Vector2(0f, lift * 0.5f), Fire(second), scale / 1.7f, count, spread);
			if (Main.rand.NextBool(3))
				new SparkParticle(at, velocity * 0.5f + new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(1.5f, 3.5f)),
					Main.rand.NextBool(3) ? Color.White : Fire(second), Main.rand.NextFloat(0.6f, 1f), 26, 0.96f, -0.03f).Emit();
		}

		// What a fast thing leaves behind: fire dragged off it, opposite to its motion.
		public static void Trail(Vector2 at, Vector2 velocity, bool second, int count = 3) {
			Burn(at, -velocity * 0.25f, second, 1.9f, count, 12f, 0.3f);
			if (velocity.LengthSquared() > 9f && Main.rand.NextBool(2))
				new RibbonParticle(at, -velocity * 0.15f, Fire(second), 8f, 22, Main.rand.NextFloat(-0.08f, 0.08f)).Emit();
		}

		// Fire flung out in a fan.
		public static void Cone(Vector2 origin, Vector2 direction, float spread, int count, float speed, bool second) {
			if (!VfxArt.Visible(origin, 300f)) return;
			for (int i = 0; i < count; i++)
				WispFlame.Emit(origin, direction.RotatedBy(Main.rand.NextFloat(-spread, spread)) * speed * Main.rand.NextFloat(0.4f, 1f),
					Fire(second), 1.2f, 1, 6f);
			for (int i = 0; i < 3; i++)
				new SparkParticle(origin, direction.RotatedBy(Main.rand.NextFloat(-spread, spread)) * speed * Main.rand.NextFloat(0.6f, 1.1f),
					i == 0 ? Color.White : Fire(second), 1f, 22, 0.95f, -0.02f).Emit();
			new RoundGlowParticle(origin + direction * 14f, direction * 2f, Fire(second), 1.1f, 12).Emit();
		}

		// Fire drawn in from around a point, so a coming attack visibly gathers its strength.
		public static void Inhale(Vector2 centre, float radius, int count, bool second) {
			if (!VfxArt.Visible(centre, 300f)) return;
			for (int i = 0; i < count; i++) {
				Vector2 from = centre + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(radius * 0.6f, radius);
				new WispOrbParticle(from, (centre - from) / 11f, Fire(second), Main.rand.NextFloat(3f, 5f), 14).Emit();
			}
			if (Main.GameUpdateCount % 3 == 0) {
				Vector2 from = centre + Main.rand.NextVector2CircularEdge(1f, 1f) * radius;
				new RoundGlowParticle(from, (centre - from) / 12f, Color.White, 0.5f, 12, 1f).Emit();
			}
		}

		// A burst of fire: flash, two rings, a ball of flame, sparks and smoke.
		public static void Blast(Vector2 at, bool second, float size = 1f) {
			Color fire = Fire(second);
			Lighting.AddLight(at, fire.ToVector3() * 1.6f * size);
			if (!VfxArt.Visible(at, 300f)) return;
			VfxShake.At(at, 2.5f * size, 0.3f, 900f);
			new RoundGlowParticle(at, Vector2.Zero, Color.White, 1.8f * size, 9).Emit();
			new RingParticle(at, fire, 8f, 90f * size, 20).Emit();
			new RingParticle(at, Color.White, 4f, 50f * size, 12).Emit();
			for (int i = 0; i < 22 * size; i++) {
				Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
				new WispOrbParticle(at + dir * Main.rand.NextFloat(14f) * size, dir * Main.rand.NextFloat(1.5f, 6f) * size, Fire(second),
					Main.rand.NextFloat(4f, 7f), Main.rand.Next(20, 30)).Emit();
			}
			for (int i = 0; i < 9; i++)
				new SparkParticle(at, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 10f) * size,
					i % 3 == 0 ? Color.White : fire, 1f, 26, 0.94f, -0.03f).Emit();
			for (int i = 0; i < 2; i++)
				new SmokeParticle(at, Main.rand.NextVector2Circular(2f, 2f), (second ? new Color(34, 14, 52) : new Color(12, 14, 22)) * Shade, 0.8f * size, 2.4f * size, 44).Emit();
		}

		// Light that never holds still, as a fire's does.
		public static void Glow(Vector2 at, bool second, float strength) {
			float flicker = 1f + 0.18f * MathF.Sin(Main.GameUpdateCount * 0.37f + at.X * 0.01f) + Main.rand.NextFloat(-0.08f, 0.08f);
			Lighting.AddLight(at, Fire(second).ToVector3() * strength * flicker);
		}
	}
}

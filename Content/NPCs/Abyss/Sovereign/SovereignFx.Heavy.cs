using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// The weight of the armour: warm metal against the cold light, so a blow reads as steel on stone and not as one more glow.
internal static partial class SovereignFx
{
	private static readonly Color Gold = new(255, 214, 140);

	// A flash, a star, flat shockwaves along the floor, a fan of dust and a spray of hot metal.
	private static void Heavy(Vector2 floorPos, float power) {
		new SpriteParticle(floorPos, Vector2.Zero, VanillaVfx.Flare, Color.White, 0.3f * power, 2.2f * power, 10).Emit(500f);
		new SpriteParticle(floorPos, Vector2.Zero, VanillaVfx.Star, Cyan, 0.4f * power, 2.4f * power, 16, 0f, 0.04f).Emit(500f);
		new RingParticle(floorPos, Gold, 10f, 240f * power, 20, 0f, new Vector2(1f, 0.2f)).Emit(500f);
		new RingParticle(floorPos, Pale, 6f, 160f * power, 14, 0f, new Vector2(1f, 0.2f)).Emit(500f);
		Color ground = Ground(floorPos);
		for (int side = -1; side <= 1; side += 2)
			for (int k = 0; k < 5; k++)
				new SmokeParticle(floorPos + new Vector2(side * k * 10f, -2f), new Vector2(side * Main.rand.NextFloat(5f, 11f) * power, -Main.rand.NextFloat(0.1f, 0.7f)),
					ground * 0.35f, 0.7f, 1.8f, 40, 0.93f, -0.01f).Emit();
		for (int i = 0; i < 10; i++)
			new SparkParticle(floorPos + Main.rand.NextVector2Circular(14f, 4f), new Vector2(Main.rand.NextFloat(-8f, 8f) * power, -Main.rand.NextFloat(4f, 12f) * power),
				i % 3 == 0 ? Pale : Gold, 0.8f, 26, 0.93f, 0.3f).Emit();
		if (power >= 1f)
			for (int i = -2; i <= 2; i++)
				new SpriteParticle(floorPos, new Vector2(i * 2.2f, -7f), VanillaVfx.Claw, Gold, 0.4f, 1f, 22, i * 0.35f, 0f, 0.94f).Emit(500f);
	}

	// Floor warning: a flat ring closes on the spot, so the player sees where and when.
	private static void Converge(Vector2 floorPos, float progress) {
		if (Main.GameUpdateCount % 10 == 0)
			new RingParticle(floorPos, Gold * 0.8f, 170f * (1f - progress) + 24f, 20f, 9, 0f, new Vector2(1f, 0.22f)).Emit();
	}

	// The cut leaves a hotter crescent inside the cold one and flings sparks off its edge.
	private static void SlashEdge(Vector2 arcCenter, float facing, float radius, float spread, int life, float width) {
		new SovereignSlashParticle(arcCenter, facing, radius * 0.92f, spread * 0.9f, width * 0.45f, Pale, System.Math.Max(5, life / 2)).Emit(radius + 140f);
		for (int i = 0; i < 6; i++) {
			float angle = facing + (Main.rand.NextFloat() - 0.5f) * 2f * spread;
			new SparkParticle(arcCenter + angle.ToRotationVector2() * radius, angle.ToRotationVector2() * Main.rand.NextFloat(2f, 6f),
				i % 2 == 0 ? Gold : Cyan, 0.7f, 16, 0.9f).Emit(radius + 140f);
		}
	}

	// A fast piece leaves a short ghost of light and a few sparks behind it.
	private static void Wake(Vector2 at, Vector2 velocity) {
		new GlowParticle(at, Vector2.Zero, Cyan * 0.7f, 0.8f, 12).Emit();
		if (Main.GameUpdateCount % 2 == 0)
			new SparkParticle(at + Main.rand.NextVector2Circular(14f, 14f), -velocity * 0.08f, Gold, 0.6f, 14, 0.9f).Emit();
	}
}

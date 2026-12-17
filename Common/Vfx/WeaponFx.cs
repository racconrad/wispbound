using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx;

// The shared look of the newer weapons: a glowing trail, a pop where something lands and sparks drawn in toward a charge.
public static class WeaponFx
{
	// A spark left behind every other tick, with a soft glow every fourth.
	public static void Trail(Projectile p, Color color, float size = 1f) {
		if (Main.dedServ || Main.GameUpdateCount % 2 != 0) return;
		new SparkParticle(p.Center, -p.velocity * 0.08f + Main.rand.NextVector2Circular(0.6f, 0.6f), color, 0.55f * size, 16, 0.9f).Emit();
		if (Main.GameUpdateCount % 4 == 0) new RoundGlowParticle(p.Center, Vector2.Zero, color * 0.7f, 0.35f * size, 14).Emit();
	}

	// A flash, a ring and a handful of sparks. `size` 1 is a bolt's hit; 3 is an explosion.
	public static void Pop(Vector2 at, Color color, float size = 1f, int sparks = 8) {
		if (Main.dedServ) return;
		new RoundGlowParticle(at, Vector2.Zero, Color.Lerp(color, Color.White, 0.5f), 0.8f * size, 10).Emit();
		new RingParticle(at, color, 4f * size, 26f * size, 16).Emit();
		for (int i = 0; i < sparks; i++)
			new SparkParticle(at, Main.rand.NextVector2Circular(5f, 5f) * size, color, 0.7f, 22, 0.9f).Emit();
	}

	// Sparks that start on a ring around `at` and fly in, for charging and for pulling.
	public static void Gather(Vector2 at, Color color, float radius, int count = 2) {
		if (Main.dedServ) return;
		for (int i = 0; i < count; i++) {
			Vector2 from = Main.rand.NextVector2CircularEdge(radius, radius);
			new SparkParticle(at + from, -from * 0.09f, color, 0.6f, 11, 0.98f).Emit();
		}
	}

	// Sparks thrown up and out of a spot that is rising or breaking.
	public static void Rise(Vector2 at, Color color, int count = 6, float spread = 14f) {
		if (Main.dedServ) return;
		for (int i = 0; i < count; i++)
			new SparkParticle(at + Main.rand.NextVector2Circular(spread, spread), new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), -Main.rand.NextFloat(1f, 3f)), color, 0.6f, 26, 0.96f).Emit();
	}
}

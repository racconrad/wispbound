using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx;

// Subtle neutral look for unmarked projectiles: short crisp streak only while moving fast, never burying small sprites.
internal static class NeutralVfxProfile
{
	public static void Draw(SpriteBatch batch, Projectile p, in VfxTrail trail, Color color, float radius, float opacity) {
		if (p.velocity.LengthSquared() < 9f || trail.Count == 0) return;
		Vector2 screen = Main.screenPosition;
		Vector2 prev = p.Center;
		int max = System.Math.Min(3, trail.Count);
		float weight = 1f;
		for (int i = 0; i < max; i++) {
			Vector2 next = trail.Sample(i);
			if (Vector2.DistanceSquared(next, prev) > 96f * 96f) break;
			VfxArt.Line(batch, prev - screen, next - screen, color, System.MathF.Max(1.5f, radius * 0.14f * weight), opacity * 0.24f * weight);
			prev = next;
			weight *= 0.65f;
		}
	}
}

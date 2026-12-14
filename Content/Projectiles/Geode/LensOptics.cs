using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles.Geode;

internal static class LensOptics
{
	public static float Trace(Vector2 start, Vector2 direction, float range, float[] samples) {
		Collision.LaserScan(start, direction, 5f, range, samples);
		return System.Math.Min(samples[0], System.Math.Min(samples[1], samples[2]));
	}

	public static bool Intersects(Vector2 start, Vector2 end, Rectangle target, ref float hitDistance) =>
		Collision.CheckAABBvLineCollision(target.TopLeft(), target.Size(), start, end, 8f, ref hitDistance);

	public static void DrawBeam(int type, Vector2 start, Vector2 direction, float length, Color color) {
        RayVfx.Draw(Main.spriteBatch, start - Main.screenPosition,
            start + direction * length - Main.screenPosition, color, 8f, 0.8f, RayStyle.Prism, type);
	}
}

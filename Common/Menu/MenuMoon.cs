using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Wispbound.Common.Menu;

// A moon of drifting grains: they turn under a fixed light and fixed craters, and some blow away as dust.
internal static class MenuMoon
{
	private static readonly Color Shade = new(24, 36, 92), Light = new(240, 248, 255);
	private static readonly (float X, float Y, float R)[] Craters =
		[(-0.25f, -0.3f, 0.22f), (0.3f, 0.15f, 0.28f), (-0.35f, 0.35f, 0.15f), (0.45f, -0.4f, 0.12f), (0f, 0.55f, 0.1f)];

	public static void Draw(SpriteBatch batch, Vector2 center, float radius, float time) {
		int count = (int)(radius * radius * 0.16f);
		for (int i = 0; i < count; i++) {
			float r = radius * MathF.Sqrt((i + 0.5f) / count);
			// The golden angle packs the disc evenly; the middle turns faster than the rim.
			float angle = i * 2.39996f + time * (0.05f + 0.09f * (1f - r / radius));
			var at = new Vector2(r * MathF.Cos(angle) + MathF.Sin(time * 0.9f + i) * 1.6f,
				r * MathF.Sin(angle) + MathF.Cos(time * 0.7f + i * 1.7f) * 1.6f);
			Vector2 n = at / radius;
			float lit = MathHelper.Clamp(0.62f + 0.62f * (n.X * 0.75f - n.Y * 0.45f), 0.08f, 1f);
			foreach (var (x, y, size) in Craters)
				if (Vector2.DistanceSquared(n, new Vector2(x, y)) < size * size) lit *= 0.55f;
			int grain = i % 5 == 0 ? 6 : 4;
			if (i % 13 == 0) {
				float gone = (time * 0.12f + WispboundMenu.Share(i, 7)) % 1f;
				at += new Vector2(-gone * radius * (0.6f + i % 7 * 0.12f), gone * radius * 0.35f * MathF.Sin(i));
				lit *= 1f - gone;
				grain = 4;
			}
			WispboundMenu.Dot(batch, center.X + at.X, center.Y + at.Y, grain, Color.Lerp(Shade, Light, lit));
		}
	}
}

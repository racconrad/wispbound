using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles.Boss.Mire;

internal static class MireMath
{
	public static bool Reaches(Rectangle target, Vector2 centre, float radius) =>
		Utils.ClosestPointInRect(target, centre).Distance(centre) <= radius;

	// The ground under a point, so marks and puddles never hang in the air.
	public static Vector2 Floor(Vector2 from) {
		int x = (int)(from.X / 16f), y = (int)(from.Y / 16f);
		for (int i = 0; i < 50 && y + i < Main.maxTilesY - 2; i++)
			if (WorldGen.SolidOrSlopedTile(x, y + i) || Main.tile[x, y + i].HasTile && Main.tileSolidTop[Main.tile[x, y + i].TileType])
				return new Vector2(x * 16f + 8f, (y + i) * 16f);
		return from + new Vector2(0f, 400f);
	}

	// How high above a floor point something can spawn without starting inside a ceiling, at most `max`.
	public static float Headroom(Vector2 floor, float max) {
		int x = (int)(floor.X / 16f), y = (int)(floor.Y / 16f);
		for (int i = 1; i * 16f <= max && y - i > 0; i++)
			if (WorldGen.SolidTile(x, y - i)) return Math.Max((i - 1) * 16f - 24f, 24f);
		return max;
	}

	// Launch velocity that lands on `to` for a shot that gains `gravity` each tick.
	public static Vector2 Lob(Vector2 from, Vector2 to, float speed, float gravity) {
		Vector2 span = to - from;
		float ticks = Math.Max(1f, span.Length() / speed);
		return new Vector2(span.X / ticks, span.Y / ticks - gravity * (ticks + 1f) / 2f);
	}
}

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
}

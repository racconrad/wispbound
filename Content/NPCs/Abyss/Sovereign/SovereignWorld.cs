using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.NPCs.Abyss;

internal static class SovereignWorld
{
	// World Y of the first solid surface at or below the point; a distant guess in open air.
	public static float FloorY(Vector2 from, int maxTiles = 60) {
		int x = Math.Clamp((int)(from.X / 16f), 1, Main.maxTilesX - 2);
		int y = Math.Clamp((int)(from.Y / 16f), 1, Main.maxTilesY - 2);
		int end = Math.Min(y + maxTiles, Main.maxTilesY - 2);
		for (int j = y; j < end; j++) {
			Tile tile = Main.tile[x, j];
			if (tile.HasUnactuatedTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]))
				return j * 16f;
		}
		return from.Y + 400f;
	}

	// World Y just under the first solid tile above the point; a distant guess in open air.
	public static float CeilingY(Vector2 from, int maxTiles = 36) {
		int x = Math.Clamp((int)(from.X / 16f), 1, Main.maxTilesX - 2);
		int y = Math.Clamp((int)(from.Y / 16f), 1, Main.maxTilesY - 2);
		int end = Math.Max(y - maxTiles, 1);
		for (int j = y; j > end; j--) {
			Tile tile = Main.tile[x, j];
			if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
				return j * 16f + 16f;
		}
		return from.Y - maxTiles * 16f;
	}

	// How far a ray from the point travels along the angle before it meets a solid tile (the first 32 px are ignored: the eye may sit in a hollow).
	public static float RayLength(Vector2 from, float angle, float max) {
		Vector2 dir = angle.ToRotationVector2();
		for (float d = 32f; d < max; d += 12f) {
			Vector2 at = from + dir * d;
			int x = (int)(at.X / 16f), y = (int)(at.Y / 16f);
			if (!WorldGen.InWorld(x, y, 2))
				return d;
			Tile tile = Main.tile[x, y];
			if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
				return d;
		}
		return max;
	}
}

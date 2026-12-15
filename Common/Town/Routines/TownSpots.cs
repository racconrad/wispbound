using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Town.Routines;

// X,Y: the tile to stand in. Focus: the pixel column of what they are looking at.
internal readonly record struct Spot(int X, int Y, float Focus, int Facing);

/// <summary>Finds where around home each activity can be done.</summary>
internal static class TownSpots
{
	public static bool IsDoor(Tile tile) => tile.HasTile && TileID.Sets.OpenDoorID[tile.TileType] >= 0;

	public static bool Solid(int x, int y) {
		if (!WorldGen.InWorld(x, y, 10)) return true;
		Tile tile = Main.tile[x, y];
		if (tile.LiquidAmount > 128 && tile.LiquidType == LiquidID.Lava) return true;
		return (WorldGen.SolidTile(x, y) || Uneven(tile) && !Main.tileSolidTop[tile.TileType]) && !IsDoor(tile);
	}

	// Slopes and half blocks make most built staircases; the game does not count them as solid.
	private static bool Uneven(Tile tile) => tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && (tile.IsHalfBlock || tile.Slope != 0);

	// How far below the tile top the feet rest on the floor under this cell.
	public static float Sink(int x, int y) {
		Tile tile = Main.tile[x, y + 1];
		return tile.HasTile && (tile.IsHalfBlock || tile.Slope != 0) ? 8f : 0f;
	}

	public static bool Floor(int x, int y) => Solid(x, y) || Main.tile[x, y].HasTile && Main.tileSolidTop[Main.tile[x, y].TileType];

	public static bool Stands(int x, int y) => Floor(x, y + 1) && !Solid(x, y) && !Solid(x, y - 1) && !Solid(x, y - 2);

	public static bool TryFind(in Activity activity, Point center, int reachX, int reachY, out Spot spot) {
		spot = default;
		int found = 0;
		if (activity.Where is Place.Sky or Place.Water) {
			for (int i = 0; i < 80; i++) {
				int x = center.X + Main.rand.Next(-reachX, reachX + 1), y = center.Y + Main.rand.Next(-reachY, reachY + 1);
				if (!Stands(x, y)) continue;
				if (activity.Where == Place.Sky) {
					if (OpenSky(x, y)) { spot = new(x, y, x * 16f + 8f, Main.rand.NextBool() ? 1 : -1); return true; }
				}
				else if (WaterBeside(x, y, out int side)) { spot = new(x, y, (x + side) * 16f + 8f, side); return true; }
			}
			return false;
		}
		for (int x = center.X - reachX; x <= center.X + reachX; x++)
			for (int y = center.Y - reachY; y <= center.Y + reachY; y++) {
				if (!WorldGen.InWorld(x, y, 10) || !Matches(activity.Tiles, x, y)) continue;
				// One candidate per piece: its lower left tile.
				if (Matches(activity.Tiles, x, y + 1) || Matches(activity.Tiles, x - 1, y)) continue;
				if (!TryBeside(activity, x, y, out Spot candidate)) continue;
				if (Main.rand.NextBool(++found)) spot = candidate;
			}
		return found > 0;
	}

	private static bool TryBeside(in Activity activity, int x, int y, out Spot spot) {
		int width = 1;
		while (width < 6 && Matches(activity.Tiles, x + width, y)) width++;
		float focus = (x + width / 2f) * 16f;
		if (activity.Where == Place.Bed) {
			int column = x + width / 2 - 1;
			spot = new(column, y, focus, Main.tile[x, y].TileFrameX < 72 ? -1 : 1);
			return width >= 4 && Stands(column, y);
		}
		foreach (int column in new[] { x - 1, x + width, x })
			// Pictures hang above the floor, so look down for somewhere to stand.
			for (int row = y; row <= y + 4; row++) {
				if (!Stands(column, row)) continue;
				spot = new(column, row, focus, focus >= column * 16f + 8f ? 1 : -1);
				return true;
			}
		spot = default;
		return false;
	}

	internal static bool Matches(int[] tiles, int x, int y) =>
		Main.tile[x, y].HasTile && Array.IndexOf(tiles, Main.tile[x, y].TileType) >= 0;

	private static bool OpenSky(int x, int y) {
		for (int up = 0; up < 25; up++) {
			Tile tile = Main.tile[x, Math.Max(10, y - up)];
			if (tile.WallType != WallID.None || Floor(x, Math.Max(10, y - up))) return false;
		}
		return true;
	}

	private static bool WaterBeside(int x, int y, out int side) {
		for (int reach = 1; reach <= 3; reach++)
			foreach (int direction in new[] { -1, 1 })
				for (int row = y; row <= y + 2; row++) {
					Tile tile = Main.tile[x + reach * direction, row];
					if (tile.LiquidAmount > 128 && tile.LiquidType == LiquidID.Water) { side = reach * direction > 0 ? 1 : -1; return true; }
				}
		side = 0;
		return false;
	}
}

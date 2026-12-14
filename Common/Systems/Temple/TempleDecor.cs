using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Leaves the corridors and rooms long abandoned: overgrown, broken, littered and dimly lit.</summary>
internal static class TempleDecor
{
	public static void Dress(TempleMaze maze) {
		Rectangle area = maze.Area;
		area.Inflate(-2, -2);
		// Structures first, so growth and litter settle on what is left standing.
		Sweep(area, TempleRuins.Break);
		Sweep(area, TempleLights.Hang);
		Sweep(area, TempleOvergrowth.Grow);
		Sweep(area, TempleLitter.Drop);
		Purge(maze.Area);
	}

	// Jungle thorns and stray boulders creep in: only brickwork and mossy earth belong here.
	private static void Purge(Rectangle area) {
		for (int x = area.X; x < area.Right; x++)
			for (int y = area.Y; y < area.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				if (tile.HasTile && tile.TileType is TileID.JungleThorns or TileID.Boulder
					&& tile.WallType == WallID.LihzahrdBrickUnsafe)
					tile.ClearTile();
			}
	}

	private delegate void Touch(int x, int y);

	private static void Sweep(Rectangle area, Touch touch) {
		for (int x = area.X; x < area.Right; x++)
			for (int y = area.Y; y < area.Bottom; y++)
				if (Inside(x, y))
					touch(x, y);
	}

	// Open temple air outside the sanctum.
	private static bool Inside(int x, int y) {
		Tile tile = Main.tile[x, y];
		return !tile.HasTile && tile.WallType == WallID.LihzahrdBrickUnsafe && !tile.RedWire
			&& StructureRooms.At(new Vector2(x, y) * 16f) != RoomKind.Sanctum;
	}

	public static bool Brick(int x, int y) => Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.LihzahrdBrick
		&& !Main.tile[x, y].RedWire && !Main.tile[x, y].HasActuator;

	public static bool Clear(int left, int top, int width, int height) {
		for (int x = left; x < left + width; x++)
			for (int y = top; y < top + height; y++)
				if (Main.tile[x, y].HasTile)
					return false;
		return true;
	}
}

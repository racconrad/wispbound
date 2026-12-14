using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

internal static class TempleBrush
{
	public static void Brick(int x, int y, ushort type = TileID.LihzahrdBrick) {
		Tile tile = Main.tile[x, y];
		tile.ClearTile();
		tile.LiquidAmount = 0;
		tile.HasTile = true;
		tile.TileType = type;
	}

	public static void Air(int x, int y) {
		Tile tile = Main.tile[x, y];
		tile.ClearTile();
		tile.LiquidAmount = 0;
		tile.WallType = WallID.LihzahrdBrickUnsafe;
	}

	// A pillar drawn on the wall: a solid one would shut the way, and no early pickaxe breaks this brick.
	public static void Column(int x, int y) {
		Tile tile = Main.tile[x, y];
		tile.WallType = WallID.LihzahrdBrick;
		WorldGen.paintWall(x, y, PaintID.BrownPaint);
	}

	public static void Put(int x, int y, int item) {
		Item sample = ContentSamples.ItemsByType[item];
		WorldGen.PlaceTile(x, y, sample.createTile, mute: true, forced: false, style: sample.placeStyle);
	}

	public static void Platform(int x, int y) => Put(x, y, ItemID.LihzahrdPlatform);
}

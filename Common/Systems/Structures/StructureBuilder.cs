using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Structures;

internal static class StructureBuilder
{
	public static Rectangle Area(string[] plan, int x, int y) => new(x - plan[0].Length / 2, y - plan.Length, plan[0].Length, plan.Length);

	// Clear of the world's edges, other structures and anything that must not be overwritten.
	public static bool Free(Rectangle area, params ushort[] ground) {
		// Vanilla refuses to build over ebonstone, mushroom grass and the like, which are exactly some biomes' ground.
		bool[] valid = (bool[])TileID.Sets.GeneralPlacementTiles.Clone();
		foreach (ushort type in ground) valid[type] = true;
		if (!WorldGen.InWorld(area.Left, area.Top, 20) || !WorldGen.InWorld(area.Right, area.Bottom, 20) || !GenVars.structures.CanPlace(area, valid, 4))
			return false;
		for (int i = area.Left - 2; i < area.Right + 2; i++)
			for (int j = area.Top - 2; j < area.Bottom + 2; j++) {
				Tile tile = Main.tile[i, j];
				if (Main.wallDungeon[tile.WallType] || tile.WallType == WallID.LihzahrdBrickUnsafe || tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Lava)
					return false;
				if (!tile.HasTile) continue;
				if (Main.tileContainer[tile.TileType] || Main.tileDungeon[tile.TileType] ||
					tile.TileType is TileID.LihzahrdBrick or TileID.DemonAltar or TileID.ShadowOrbs or TileID.ShimmerBlock or TileID.Larva)
					return false;
			}
		return true;
	}

	// Cells with these marks are open to the sky or solid, so they get no back wall.
	private const string Unwalled = "#AaVsR,h";

	public static void Build(string[] plan, StructureStyle style, Rectangle area) {
		Item platform = ContentSamples.ItemsByType[style.Platform];
		Each(plan, area, (cell, i, j) => {
			Tile tile = Main.tile[i, j];
			tile.ClearEverything();
			if (Unwalled.IndexOf(cell) < 0) tile.WallType = style.Wall;
			switch (cell) {
				case '#': WorldGen.PlaceTile(i, j, style.Block, true, true); break;
				case '=': WorldGen.PlaceTile(i, j, platform.createTile, true, true, style: platform.placeStyle); break;
				case 'A': Set(i, j, style.Accent); break;
				case 'a': Set(i, j, style.Accent2); break;
				case 'I': Set(i, j, style.Column); break;
				case 'g': tile.WallType = style.Glass; break;
				case '~': (tile.LiquidType, tile.LiquidAmount) = (LiquidID.Water, 255); break;
				case 'h':
					WorldGen.PlaceTile(i, j, style.Block, true, true);
					tile.IsHalfBlock = true;
					break;
			}
		});
		// Furnish once every floor exists.
		Each(plan, area, (cell, i, j) => {
			switch (cell) {
				case 'C': Chest(i, j, style.Chest); break;
				case 'L': Lamp(i, j, style.Lamp, platform); break;
				case 'F': Place(i, j, style.Furniture[WorldGen.genRand.Next(style.Furniture.Length)]); break;
				case 'H': Place(i, j, style.Hanging); break;
				case 'B': Place(i, j, style.Banner); break;
				case 'P': WorldGen.PlacePot(i, j, TileID.Pots, style.Pots + WorldGen.genRand.Next(3)); break;
			}
		});
		Each(plan, area, (cell, i, j) => StructureDecor.Place(cell, i, j, style));
		WorldGen.RangeFrame(area.Left - 1, area.Top - 1, area.Right + 1, area.Bottom + 1);
		GenVars.structures?.AddProtectedStructure(area, 6);
	}

	// Candles only stand on tables and platforms, so theirs comes with a shelf.
	private static void Lamp(int i, int j, int itemType, Item platform) {
		Item lamp = ContentSamples.ItemsByType[itemType];
		if (lamp.createTile != TileID.Candles) {
			Place(i, j, itemType);
			return;
		}
		WorldGen.PlaceTile(i, j, platform.createTile, true, true, style: platform.placeStyle);
		WorldGen.PlaceTile(i, j - 1, TileID.Candles, true, true, style: lamp.placeStyle);
	}

	private static void Each(string[] plan, Rectangle area, Action<char, int, int> act) {
		for (int row = 0; row < area.Height; row++)
			for (int col = 0; col < area.Width; col++)
				if (plan[row][col] != ' ') act(plan[row][col], area.Left + col, area.Top + row);
	}

	public static void Set(int i, int j, ushort type) {
		Tile tile = Main.tile[i, j];
		tile.HasTile = true;
		tile.TileType = type;
	}

	public static void Chest(int x, int y, int itemType) {
		Item item = ContentSamples.ItemsByType[itemType];
		WorldGen.AddBuriedChest(x, y, 0, false, item.placeStyle, false, (ushort)item.createTile);
	}

	public static void Place(int x, int y, int itemType) {
		Item item = ContentSamples.ItemsByType[itemType];
		WorldGen.PlaceObject(x, y, item.createTile, true, item.placeStyle);
	}
}

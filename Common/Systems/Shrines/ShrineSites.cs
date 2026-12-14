using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Shrines;

/// <summary>Finds buried ground for each shrine, never over anything somebody built.</summary>
internal static class ShrineSites
{
	private const int Attempts = 6000;

	/// <summary>Deep in the caverns at the far side of the world from the Shimmer.</summary>
	public static Point? FarFromShimmer() {
		bool right = GenVars.shimmerPosition.X < Main.maxTilesX / 2;
		int rock = (int)Main.rockLayer, deep = rock + (Main.UnderworldLayer - rock) / 2;
		int left = right ? Main.maxTilesX - 500 : 80;
		return Search(new Rectangle(left, deep, 420, Main.UnderworldLayer - 60 - deep), Solid)
			?? Search(new Rectangle(right ? Main.maxTilesX / 2 : 80, rock, Main.maxTilesX / 2 - 80, Main.UnderworldLayer - 60 - rock), Solid);
	}

	/// <summary>Under the roots of one of the world's living trees.</summary>
	public static Point? UnderGreatTree() {
		var trees = new List<Point>();
		for (int x = 100; x < Main.maxTilesX - 100; x += 3)
			for (int y = 50; y < Main.worldSurface + 100; y++)
				if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.LivingWood) {
					if (trees.Count == 0 || x - trees[^1].X > 40)
						trees.Add(new Point(x, Deepest(x, y)));
					break;
				}
		while (trees.Count > 0) {
			int index = WorldGen.genRand.Next(trees.Count);
			Point tree = trees[index];
			trees.RemoveAt(index);
			for (int down = ShrineBuilder.Height; down < 90; down += 4)
				foreach (int side in new[] { 0, -12, 12, -24, 24 }) {
					var floor = new Point(tree.X + side, tree.Y + down);
					if (Fits(ShrineBuilder.Area(floor), 0.5f))
						return floor;
				}
		}
		return null;
	}

	private static int Deepest(int x, int from) {
		int deepest = from;
		for (int column = x - 12; column <= x + 12; column++)
			for (int y = from; y < Math.Min(Main.maxTilesY - 200, from + 250); y++)
				if (Main.tile[column, y].HasTile && Main.tile[column, y].TileType == TileID.LivingWood)
					deepest = Math.Max(deepest, y);
		return deepest;
	}

	public static Point? NearShimmer() {
		var at = new Point((int)GenVars.shimmerPosition.X, (int)GenVars.shimmerPosition.Y);
		return Search(new Rectangle(at.X - 260, at.Y - 120, 520, 260), Solid) ?? Search(Caverns(), Solid);
	}

	/// <summary>Deep in the jungle, with room for the tree above and nothing built anywhere near.</summary>
	public static Point? Jungle() {
		var search = new Rectangle(100, (int)Main.worldSurface + 80, Main.maxTilesX - 200,
			Main.UnderworldLayer - (int)Main.worldSurface - 160);
		for (int reach = 45; reach >= 10; reach -= 35)
			for (int attempt = 0; attempt < Attempts * 4; attempt++) {
				Point floor = Random(search);
				if (!WorldGen.InWorld(floor.X, floor.Y, 60) || !Main.tile[floor.X, floor.Y].HasTile
					|| Main.tile[floor.X, floor.Y].TileType != TileID.JungleGrass)
					continue;
				Rectangle shrine = ShrineBuilder.Area(floor), whole = Rectangle.Union(shrine, ShrineGreatTree.Area(shrine));
				if (!Fits(whole, 0.45f))
					continue;
				whole.Inflate(reach, reach);
				if (!Built(whole))
					return floor;
			}
		return null;
	}

	/// <summary>The underground desert most of the time, any cavern otherwise.</summary>
	public static Point? Caves() {
		Rectangle desert = GenVars.UndergroundDesertLocation;
		if (desert.Width > 100 && !WorldGen.genRand.NextBool(4) && Search(desert, Sandy) is { } found)
			return found;
		return Search(Caverns(), Solid) ?? Search(desert, Sandy);
	}

	public static bool IsDesert(Point floor) => GenVars.UndergroundDesertLocation.Contains(floor);

	private static Rectangle Caverns() => new(100, (int)Main.rockLayer, Main.maxTilesX - 200,
		Main.UnderworldLayer - 60 - (int)Main.rockLayer);

	private static bool Solid(Point floor) => Fits(ShrineBuilder.Area(floor), 0.75f);

	// Sandstone country is full of tunnels, so it asks for less.
	private static bool Sandy(Point floor) => Fits(ShrineBuilder.Area(floor), 0.45f);

	private static Point Random(Rectangle area) =>
		new(WorldGen.genRand.Next(area.Left, area.Right), WorldGen.genRand.Next(area.Top, area.Bottom));

	private static Point? Search(Rectangle area, Predicate<Point> fits) {
		for (int attempt = 0; attempt < Attempts && area.Width > 0 && area.Height > 0; attempt++) {
			Point floor = Random(area);
			if (WorldGen.InWorld(floor.X, floor.Y, 60) && fits(floor))
				return floor;
		}
		return null;
	}

	// Mostly buried, dry of lava and shimmer, and free of anything built or protected.
	private static bool Fits(Rectangle area, float buried) {
		if (!WorldGen.InWorld(area.Left, area.Top, 45) || !WorldGen.InWorld(area.Right, area.Bottom, 45)
			|| !GenVars.structures.CanPlace(area, AllTiles, 2) || Built(area))
			return false;
		int solid = 0;
		for (int x = area.Left; x < area.Right; x++)
			for (int y = area.Top; y < area.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				if (tile.LiquidAmount > 0 && tile.LiquidType != LiquidID.Water)
					return false;
				if (tile.HasTile && Main.tileSolid[tile.TileType])
					solid++;
			}
		return solid >= area.Width * area.Height * buried;
	}

	private static bool[] allTiles;

	private static bool[] AllTiles {
		get {
			if (allTiles == null || allTiles.Length != Terraria.ModLoader.TileLoader.TileCount) {
				allTiles = new bool[Terraria.ModLoader.TileLoader.TileCount];
				Array.Fill(allTiles, true);
			}
			return allTiles;
		}
	}

	private static bool Built(Rectangle area) {
		foreach ((_, Rectangle room) in StructureRooms.All)
			if (room.Intersects(area))
				return true;
		for (int x = area.Left; x < area.Right; x++)
			for (int y = area.Top; y < area.Bottom; y++) {
				if (!WorldGen.InWorld(x, y, 2))
					continue;
				Tile tile = Main.tile[x, y];
				if (Main.wallDungeon[tile.WallType] || tile.WallType == WallID.LihzahrdBrickUnsafe || tile.HasTile
					&& (Main.tileDungeon[tile.TileType] || Main.tileContainer[tile.TileType]
						|| tile.TileType is TileID.LihzahrdBrick or TileID.Hive or TileID.WoodBlock or TileID.GrayBrick
							or TileID.Platforms or TileID.Statues))
					return true;
			}
		return false;
	}
}

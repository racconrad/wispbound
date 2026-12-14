using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Structures;

// The chamber among a living tree's roots: a pond, hanging roots and vines, and the chest on a dais under the trunk.
internal static class LivingTreeHeart
{
	private const int Half = 14, Height = 11, Drop = 16, Shell = 2;

	public static Rectangle? TryBuild(int x, int ground) {
		int floor = ground + Drop;
		Rectangle area = new(x - Half - Shell, floor - Height - Shell - 1, (Half + Shell) * 2 + 1, Height + Shell + 5);
		if (!StructureBuilder.Free(area, TileID.LivingWood, TileID.LeafBlock)) return null;

		int[] heights = new int[Half * 2 + 1];
		for (int dx = -Half; dx <= Half; dx++) {
			double arch = Math.Sqrt(1.0 - dx * dx / (double)((Half + 1) * (Half + 1)));
			heights[dx + Half] = Math.Clamp((int)Math.Round(Height * arch) + WorldGen.genRand.Next(-1, 2), 5, Height);
		}

		Carve(area, x, floor, heights);
		Shaft(x, ground - 7, floor - 4, floor - heights[Half]);
		Pond(x, floor);
		Furnish(x, floor, heights);
		Greenery(x, floor, heights);
		WorldGen.RangeFrame(area.Left - 1, ground - 8, area.Right + 1, area.Bottom + 1);
		GenVars.structures.AddProtectedStructure(area, 4);
		return area;
	}

	private static void Carve(Rectangle area, int x, int floor, int[] heights) {
		for (int i = area.Left; i < area.Right; i++) {
			int dx = i - x, height = heights[Math.Clamp(dx, -Half, Half) + Half];
			for (int j = floor - height - Shell; j < area.Bottom; j++) {
				bool air = Math.Abs(dx) <= Half && j >= floor - height && j < floor;
				Tile tile = Main.tile[i, j];
				tile.ClearEverything();
				tile.WallType = WallID.LivingWoodUnsafe;
				if (!air) StructureBuilder.Set(i, j, TileID.LivingWood);
			}
		}
		// Patches of leaves on the back wall.
		for (int patch = 0; patch < 7; patch++) {
			int px = x + WorldGen.genRand.Next(-Half + 2, Half - 1), py = floor - WorldGen.genRand.Next(3, Height - 2);
			for (int i = px - 3; i <= px + 3; i++)
				for (int j = py - 2; j <= py + 2; j++)
					if ((i - px) * (i - px) + (j - py) * (j - py) * 2 <= 9 && !Main.tile[i, j].HasTile)
						Main.tile[i, j].WallType = WallID.LivingLeaf;
		}
	}

	// Platforms from the trunk down to the dais, close enough to climb back.
	private static void Shaft(int x, int top, int bottom, int ceiling) {
		for (int j = top; j <= bottom; j++)
			for (int i = x - 1; i <= x + 1; i++) {
				Tile tile = Main.tile[i, j];
				tile.HasTile = false;
				if (j < ceiling) tile.WallType = WallID.LivingWoodUnsafe;
				if ((bottom - j) % 5 == 0) WorldGen.PlaceTile(i, j, TileID.Platforms, true, true, style: 23);
			}
	}

	private static void Pond(int x, int floor) {
		for (int i = x - 11; i <= x - 6; i++)
			for (int j = floor; j <= floor + 1; j++) {
				Tile tile = Main.tile[i, j];
				tile.HasTile = false;
				tile.LiquidType = LiquidID.Water;
				tile.LiquidAmount = 255;
			}
	}

	private static void Greenery(int x, int floor, int[] heights) {
		for (int dx = -Half; dx <= Half; dx++) {
			int i = x + dx, ceiling = floor - heights[dx + Half];
			// Grass on the floor, with flowers and mushrooms.
			if (Main.tile[i, floor].HasTile) {
				StructureBuilder.Set(i, floor, TileID.Grass);
				if (!Main.tile[i, floor - 1].HasTile && WorldGen.genRand.NextBool(2)) StructureDecor.Flower(i, floor - 1);
			}
			if (Math.Abs(dx) < 3) continue;
			if (WorldGen.genRand.NextBool(3)) {
				StructureBuilder.Set(i, ceiling, TileID.LeafBlock);
				for (int j = ceiling + 1, end = j + WorldGen.genRand.Next(1, 4); j < end; j++)
					StructureBuilder.Set(i, j, TileID.Vines);
			}
			else if (Math.Abs(dx) is 6 or 12) {
				// Roots breaking through the ceiling.
				for (int j = ceiling, end = j + WorldGen.genRand.Next(2, 4); j < end; j++)
					StructureBuilder.Set(i, j, TileID.LivingWood);
			}
		}
	}

	private static void Furnish(int x, int floor, int[] heights) {
		for (int i = x - 3; i <= x + 3; i++) {
			Main.tile[i, floor - 1].ClearTile();
			StructureBuilder.Set(i, floor - 1, TileID.LivingWood);
		}
		for (int i = x + 4; i <= x + 12; i++)
			for (int j = floor - 4; j < floor; j++) Main.tile[i, j].ClearTile();
		StructureBuilder.Chest(x, floor - 2, ItemID.LivingWoodChest);
		WorldGen.PlaceObject(x + 6, floor - 1, TileID.Loom, true);
		StructureBuilder.Place(x + 10, floor - 1, ItemID.LivingWoodWorkBench);
		foreach (int dx in new[] { -4, 4 }) {
			int top = floor - heights[dx + Half];
			StructureBuilder.Set(x + dx, top - 1, TileID.LivingWood);
			Main.tile[x + dx, top].ClearTile();
			Main.tile[x + dx, top + 1].ClearTile();
			StructureBuilder.Place(x + dx, top, ItemID.LivingWoodLantern);
		}
	}
}

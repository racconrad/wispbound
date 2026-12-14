using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Cave;

// Small stories in ordinary caves, made only of vanilla blocks: abandoned miner camps, shallow pools that glow
// (CaveAmbience lights them), and nooks with cobwebs and bones.
public class CaveDetailsWorld : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
		tasks.Insert(index < 0 ? tasks.Count : index, new PassLegacy("Wispbound Cave Details", (_, _) => Generate()));
	}

	private static void Generate() {
		int scale = Math.Max(1, Main.maxTilesX / 4200);
		int camps = 0, pools = 0, nooks = 0;
		for (int attempt = 0; attempt < 300000; attempt++) {
			int x = WorldGen.genRand.Next(80, Main.maxTilesX - 80), y = WorldGen.genRand.Next((int)Main.rockLayer, Main.UnderworldLayer - 60);
			if (!CaveDecor.Free(x, y) || !CaveDecor.Solid(x, y + 1) || CaveDecor.Protected(x, y)) continue;
			if (camps < 8 * scale && Camp(x, y)) camps++;
			else if (pools < 25 * scale && Pool(x, y)) pools++;
			else if (nooks < 40 * scale && Nook(x, y)) nooks++;
			if (camps >= 8 * scale && pools >= 25 * scale && nooks >= 40 * scale) break;
		}
	}

	// A flat run of floor with room above it, measured from (x, y) to the right.
	private static bool Flat(int x, int y, int width, int height) {
		for (int i = x; i < x + width; i++) {
			if (!CaveDecor.Solid(i, y + 1)) return false;
			for (int j = y - height + 1; j <= y; j++)
				if (!CaveDecor.Free(i, j) || CaveDecor.Protected(i, j)) return false;
		}
		return true;
	}

	// Rails on the floor, a wooden support frame, a lantern, crates and a small chest of a miner's things.
	private static bool Camp(int x, int y) {
		const int Width = 14;
		if (!Flat(x, y, Width, 7)) return false;
		for (int i = x; i < x + Width; i++) WorldGen.PlaceTile(i, y, TileID.MinecartTrack, true, true);
		foreach (int post in new[] { x + 2, x + Width - 3 })
			for (int j = y - 6; j < y; j++) {
				Tile beam = Main.tile[post, j];
				beam.HasTile = true;
				beam.TileType = TileID.WoodenBeam;
			}
		for (int i = x + 2; i <= x + Width - 3; i++) {
			Tile top = Main.tile[i, y - 6];
			top.HasTile = true;
			top.TileType = TileID.WoodBlock;
		}
		WorldGen.PlaceTile(x + Width / 2, y - 5, TileID.Torches, true, true);
		Item crate = ContentSamples.ItemsByType[ItemID.WoodenCrate];
		WorldGen.PlaceObject(x + 4, y - 1, crate.createTile, true, crate.placeStyle);
		int chest = WorldGen.PlaceChest(x + Width - 6, y - 1, TileID.Containers, false, 0);
		if (chest >= 0) {
			int[] loot = { ItemID.Torch, ItemID.Rope, ItemID.MiningPotion, ItemID.SilverCoin, ItemID.Bomb };
			int[] stacks = { WorldGen.genRand.Next(10, 25), WorldGen.genRand.Next(20, 50), 1, WorldGen.genRand.Next(10, 40), WorldGen.genRand.Next(2, 6) };
			for (int s = 0; s < loot.Length; s++) {
				Main.chest[chest].item[s].SetDefaults(loot[s]);
				Main.chest[chest].item[s].stack = stacks[s];
			}
		}
		WorldGen.RangeFrame(x - 1, y - 7, x + Width + 1, y + 1);
		return true;
	}

	// A shallow pool dug into a flat floor and filled with water; CaveAmbience gives it its glow.
	private static bool Pool(int x, int y) {
		int width = WorldGen.genRand.Next(5, 9);
		if (!Flat(x, y, width, 3)) return false;
		for (int i = x; i < x + width; i++) {
			int depth = i == x || i == x + width - 1 ? 1 : 2;
			for (int d = 1; d <= depth; d++) {
				Tile tile = Main.tile[i, y + d];
				if (Main.tileContainer[tile.TileType]) return false;
				tile.HasTile = false;
				tile.LiquidType = LiquidID.Water;
				tile.LiquidAmount = 255;
			}
		}
		WorldGen.RangeFrame(x - 1, y, x + width + 1, y + 4);
		return true;
	}

	// A dead end closed on three sides: cobwebs in the corner and a pile of bones on the floor.
	private static bool Nook(int x, int y) {
		bool left = CaveDecor.Solid(x - 1, y), right = CaveDecor.Solid(x + 1, y);
		if (!(left ^ right) || !CaveDecor.Solid(x, y - 3)) return false;
		for (int j = y - 2; j <= y; j++)
			for (int i = x - 2; i <= x + 2; i++)
				if (CaveDecor.Free(i, j) && WorldGen.genRand.NextBool(2)) WorldGen.PlaceTile(i, j, TileID.Cobweb, true);
		WorldGen.PlaceTile(x, y, TileID.LargePiles, true, false, -1, WorldGen.genRand.Next(7));
		return true;
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Tiles;

namespace Wispbound.Common.Systems
{
	public class GeodeWorldGen : ModSystem
	{
		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			if (!WorldFeatures.GeodeCaves) return;
			// Late, so the Shimmer already exists and nothing built afterwards carves through the chambers.
			int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
			if (index < 0)
				index = tasks.Count;
			tasks.Insert(index, new PassLegacy("Wispbound Geode", Generate));
		}

		private static void Generate(GenerationProgress progress, GameConfiguration configuration) {
			if (Main.netMode == NetmodeID.MultiplayerClient || Main.maxTilesX < 400 || Main.maxTilesY < 200)
				return;
			Point shimmer = new((int)GenVars.shimmerPosition.X, (int)GenVars.shimmerPosition.Y);
			if (shimmer.X <= 0)
				return;
			progress.Message = Language.GetTextValue("Mods.Wispbound.WorldGen.Geode");
			// One geode field on each side of the lake, never on top of it.
			foreach (int side in new[] { -1, 1 })
				BuildField(shimmer, side);
		}

		private static void BuildField(Point shimmer, int side) {
			for (int attempt = 0; attempt < 30; attempt++) {
				int x = shimmer.X + side * WorldGen.genRand.Next(115, 146);
				int y = shimmer.Y + WorldGen.genRand.Next(-25, 26);
				Rectangle area = new Rectangle(x - 90, y - 40, 180, 80);
				if (!WorldGen.InWorld(x - 90, y - 40, 10) || !WorldGen.InWorld(x + 90, y + 40, 10) ||
					!GenVars.structures.CanPlace(area) || WorldStructure.ContainsProtectedTiles(area))
					continue;
				int count = WorldGen.genRand.Next(3, 6);
				int firstX = x - (count - 1) * 11;
				for (int i = 0; i < count; i++)
					CarveChamber(firstX + i * 22, y, WorldGen.genRand.Next(14, 27), WorldGen.genRand.Next(11, 18));
				ushort stone = TileID.Stone;
				for (int i = x - 85; i < x + 85; i++) {
					for (int j = y - 35; j < y + 35; j++) {
						Tile tile = Main.tile[i, j];
						if (tile.HasTile && tile.TileType == stone && WorldGen.genRand.NextBool(65))
							WorldGen.OreRunner(i, j, 3, 3, TileID.Amethyst);
					}
				}
				BuildVault(firstX - 6, y - 4);
				GenVars.structures.AddProtectedStructure(area);
				return;
			}
		}

		private static void CarveChamber(int x, int y, int radiusX, int radiusY) {
			int shell = WorldGen.genRand.Next(3, 6);
			for (int dx = -radiusX - shell; dx <= radiusX + shell; dx++) {
				for (int dy = -radiusY - shell; dy <= radiusY + shell; dy++) {
					if (!WorldGen.InWorld(x + dx, y + dy, 10))
						continue;
					float inner = dx * dx / (float)(radiusX * radiusX) + dy * dy / (float)(radiusY * radiusY);
					float outer = dx * dx / (float)((radiusX + shell) * (radiusX + shell)) +
						dy * dy / (float)((radiusY + shell) * (radiusY + shell));
					Tile tile = Main.tile[x + dx, y + dy];
					if (inner < 1f) {
						tile.ClearEverything();
					}
					else if (outer <= 1f && tile.HasTile && (tile.TileType == TileID.Stone || tile.TileType == TileID.Dirt)) {
						SetStone(x + dx, y + dy);
					}
				}
			}
			for (int dx = -radiusX / 2; dx <= radiusX / 2; dx += 8) {
				int ceiling = y - (int)(radiusY * Math.Sqrt(1f - dx * dx / (float)(radiusX * radiusX)));
				int length = WorldGen.genRand.Next(2, 5);
				for (int depth = 0; depth < length; depth++) {
					for (int width = -(length - depth) / 2; width <= (length - depth) / 2; width++)
						SetStone(x + dx + width, ceiling + depth);
				}
			}
		}

		private static void SetStone(int x, int y) {
			if (!WorldGen.InWorld(x, y, 10))
				return;
			Tile tile = Main.tile[x, y];
			tile.ClearEverything();
			tile.TileType = TileID.Stone;
			tile.HasTile = true;
		}

		public static void BuildVault(int x, int y) {
			if (Main.netMode == NetmodeID.MultiplayerClient || !WorldGen.InWorld(x, y, 10) || !WorldGen.InWorld(x + 11, y + 7, 10))
				return;
			for (int i = x; i < x + 12; i++) {
				for (int j = y; j < y + 8; j++) {
					Tile tile = Main.tile[i, j];
					if (Main.wallDungeon[tile.WallType] || tile.HasTile && (Main.tileFrameImportant[tile.TileType] || Main.tileDungeon[tile.TileType] || tile.TileType == TileID.LihzahrdBrick))
						return;
				}
			}
			for (int i = x; i < x + 12; i++) {
				for (int j = y; j < y + 8; j++) {
					Main.tile[i, j].ClearEverything();
					Main.tile[i, j].WallType = WallID.Stone;
					if (i == x || i == x + 11 || j == y || j == y + 7)
						SetStone(i, j);
				}
			}
			int index = WorldGen.PlaceChest(x + 5, y + 6, TileID.Containers, false, 1);
			WorldStructure.Sync(x, y, 12, 8, index, 1);
			if (index < 0)
				return;
			Chest chest = Main.chest[index];
			chest.name = "Geode Vault";
			int[] types = [WorldGen.genRand.NextBool() ? ModContent.ItemType<ShardCaster>() : ModContent.ItemType<FacetYoyo>(),
				ModContent.ItemType<PrismShard>(), ItemID.Torch, ItemID.Bomb, ItemID.HealingPotion, ItemID.SilverCoin];
			int[] stacks = [1, WorldGen.genRand.Next(10, 19), 12, WorldGen.genRand.Next(6, 11), 3, WorldGen.genRand.Next(20, 41)];
			for (int slot = 0; slot < types.Length; slot++) {
				chest.item[slot].SetDefaults(types[slot]);
				chest.item[slot].stack = stacks[slot];
			}
		}
	}
}

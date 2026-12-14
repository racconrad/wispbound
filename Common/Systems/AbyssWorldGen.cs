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
using Terraria.DataStructures;
using Wispbound.Content.Items;
using Wispbound.Content.Tiles;

namespace Wispbound.Common.Systems
{
	public class AbyssWorldGen : ModSystem
	{
		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			if (!WorldFeatures.HollowDeep) return;
			// The Dungeon pass ignores protected structures, so build after it to avoid being carved through.
			int index = tasks.FindIndex(t => t.Name.Equals("Dungeon"));
			if (index >= 0)
				index++;
			else {
				index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
				if (index < 0) index = tasks.Count;
			}
			tasks.Insert(index, new PassLegacy("Wispbound Hollow Deep", Generate));
		}

		private static bool Safe(Rectangle area) {
			if (!WorldGen.InWorld(area.X, area.Y, 10) || !WorldGen.InWorld(area.Right - 1, area.Bottom - 1, 10)) return false;
			if (WorldGen.gen && !GenVars.structures.CanPlace(area, 12)) return false;
			if (Cave.MarbleSanctum.Bounds.Width > 0 && area.Intersects(Cave.MarbleSanctum.Bounds)) return false;
			// Loose natural decor (pots, stalactites, gems) is dug away; only containers, altars, dungeon and temple stop it.
			for (int x = area.X; x < area.Right; x++) {
				for (int y = area.Y; y < area.Bottom; y++) {
					Tile tile = Main.tile[x, y];
					if (Main.wallDungeon[tile.WallType] || Main.wallHouse[tile.WallType] || tile.HasTile && (Main.tileContainer[tile.TileType] || Main.tileDungeon[tile.TileType] ||
						tile.TileType is TileID.LihzahrdBrick or TileID.DemonAltar or TileID.Platforms)) return false;
				}
			}
			return true;
		}

		private static void Generate(GenerationProgress progress, GameConfiguration configuration) {
			progress.Message = Language.GetTextValue("Mods.Wispbound.WorldGen.HollowDeep");
			TryBuild();
		}

		private static bool tried;

		public override void ClearWorld() => tried = false;

		// Worlds made before the arena existed get it the first time they load.
		public override void PostUpdateWorld() {
			if (tried || !WorldFeatures.HollowDeep || AbyssArena.Bounds.Width > 0 || Main.netMode == NetmodeID.MultiplayerClient) return;
			tried = true;
			if (TryBuild() && Main.netMode == NetmodeID.Server)
				NetMessage.SendTileSquare(-1, AbyssArena.Bounds.X, AbyssArena.Bounds.Y, AbyssArena.Bounds.Width, AbyssArena.Bounds.Height);
		}

		private static bool TryBuild() {
			int left = Math.Max(10, (int)(Main.maxTilesX * 0.40)), right = Math.Min(Main.maxTilesX - 10, (int)(Main.maxTilesX * 0.60));
			int top = Math.Max(10, Main.UnderworldLayer - 300), bottom = Math.Min(Main.maxTilesY - 10, Main.UnderworldLayer - 60);
			if (Main.netMode == NetmodeID.MultiplayerClient || Main.maxTilesX < 400 || Main.maxTilesY < 400 ||
				right - left < 321 || bottom - top < 181) return false;
			for (int attempt = 0; attempt < 300; attempt++) {
				Rectangle area = new Rectangle(WorldGen.genRand.Next(left, right - 320), WorldGen.genRand.Next(top, bottom - 180), 321, 181);
				if (!Safe(area)) continue;
				byte[,] shape = new byte[321, 181];
				int[] heights = [WorldGen.genRand.Next(78, 103), 90, WorldGen.genRand.Next(78, 103)];
				int tunnels = WorldGen.genRand.Next(5, 9);
				for (int i = 0; i < tunnels; i++) {
					int start = i % 3, end = (i + 1) % 3, bend = WorldGen.genRand.Next(18, 33) * (WorldGen.genRand.NextBool() ? 1 : -1);
					int radius = WorldGen.genRand.Next(4, 8), shell = WorldGen.genRand.Next(4, 7);
					for (int step = 0; step <= 80; step++) {
						double t = step / 80d;
						int x = (int)(60 + 100 * (start + (end - start) * t));
						int y = (int)(heights[start] + (heights[end] - heights[start]) * t + Math.Sin(t * Math.PI) * bend + Math.Sin(t * Math.PI * 3) * 8);
						Ellipse(shape, x, y, radius, radius, shell);
					}
				}
				for (int i = 0; i < 3; i++)
					Ellipse(shape, 60 + i * 100, heights[i], WorldGen.genRand.Next(29, 37), WorldGen.genRand.Next(21, 28), WorldGen.genRand.Next(4, 7));
				for (int x = 0; x < 321; x++) {
					for (int y = 0; y < 181; y++) {
						if (shape[x, y] == 0) continue;
						Tile tile = Main.tile[area.X + x, area.Y + y];
						tile.ClearEverything();
						if (shape[x, y] == 1) { tile.HasTile = true; tile.TileType = TileID.Granite; }
						else tile.WallType = WallID.GraniteBlock;
					}
				}
				Polish(area, shape);
				// Abandoned: crumbled stonework, torn walls, cobwebs, a few lamps still lit and chests left behind.
				Cave.RuinDecor.Crumble(area, 140, TileID.GraniteBlock, TileID.GraniteColumn);
				Cave.RuinDecor.WallHoles(area, 30);
				Cave.RuinDecor.Cobwebs(area, 18);
				Cave.RuinDecor.Lamps(area, 18, ItemID.GraniteLamp, ItemID.GraniteCandle, ItemID.GraniteCandelabra);
				Cave.RuinDecor.Chests(area, 3, 50, ItemID.GraniteChest);
				// The altar stands on the floor of the middle cavern.
				int floorY = area.Y + heights[1];
				while (floorY < area.Bottom - 2 && !Main.tile[area.X + 160, floorY + 1].HasTile) floorY++;
				BuildAltar(area.X + 160, floorY);
				if (WorldGen.gen) GenVars.structures.AddProtectedStructure(area, 12);
				AbyssArena.Bounds = area;
				WorldGen.RangeFrame(area.X, area.Y, area.Right, area.Bottom);
				return true;
			}
			return false;
		}

		// Only granite: the rock that faces the open cavern is polished granite, the floor carries broken granite
		// columns and glowstones, so nothing of another biome breaks the look.
		private static void Polish(Rectangle area, byte[,] shape) {
			ushort glowstone = (ushort)ModContent.TileType<Content.Tiles.Cave.GraniteGlowstoneTile>();
			for (int x = 1; x < 320; x++) {
				for (int y = 1; y < 180; y++) {
					if (shape[x, y] != 1) continue;
					bool open = shape[x - 1, y] == 2 || shape[x + 1, y] == 2 || shape[x, y - 1] == 2 || shape[x, y + 1] == 2;
					if (open) Main.tile[area.X + x, area.Y + y].TileType = TileID.GraniteBlock;
				}
			}
			for (int x = 2; x < 318; x++) {
				for (int y = 4; y < 179; y++) {
					if (shape[x, y] != 2 || shape[x, y + 1] != 1) continue;
					int wx = area.X + x, wy = area.Y + y;
					int roll = WorldGen.genRand.Next(100);
					if (roll < 6) {
						// A broken column: two to five blocks of granite column standing on the floor.
						int tall = WorldGen.genRand.Next(2, 6);
						for (int k = 0; k < tall && shape[x, y - k] == 2; k++) {
							Tile column = Main.tile[wx, wy - k];
							column.HasTile = true;
							column.TileType = TileID.GraniteColumn;
						}
					}
					else if (roll < 10) Cave.CaveDecor.Furnishing(wx, wy, 4, 4, TileID.GraniteBlock, glowstone, WorldGen.genRand.Next(3), level: true);
				}
			}
		}

		private static void Ellipse(byte[,] shape, int x, int y, int rx, int ry, int shell) {
			for (int dx = -rx - shell; dx <= rx + shell; dx++) {
				for (int dy = -ry - shell; dy <= ry + shell; dy++) {
					if (x + dx < 0 || x + dx >= 321 || y + dy < 0 || y + dy >= 181) continue;
					if (dx * dx / (double)((rx + shell) * (rx + shell)) + dy * dy / (double)((ry + shell) * (ry + shell)) > 1) continue;
					byte value = (byte)(dx * dx / (double)(rx * rx) + dy * dy / (double)(ry * ry) < 1 ? 2 : 1);
					shape[x + dx, y + dy] = Math.Max(shape[x + dx, y + dy], value);
				}
			}
		}

		// The summoning altar in the middle cavern: a stepped dais of polished granite with a single chest on top and
		// two display dolls in pieces of wooden armour keeping watch on either side.
		private static void BuildAltar(int cx, int floor) {
			if (Main.netMode == NetmodeID.MultiplayerClient || !WorldGen.InWorld(cx - 14, floor - 12, 10) || !WorldGen.InWorld(cx + 14, floor + 2, 10)) return;
			for (int dx = -14; dx <= 14; dx++) {
				for (int dy = -12; dy <= 2; dy++) {
					Tile tile = Main.tile[cx + dx, floor + dy];
					tile.ClearTile();
					if (dy > 0) { tile.HasTile = true; tile.TileType = TileID.GraniteBlock; }
					else tile.WallType = WallID.GraniteBlock;
				}
			}
			// Three steps up to the chest.
			for (int step = 0; step < 3; step++)
				for (int dx = -7 + step * 2; dx <= 7 - step * 2; dx++) {
					Tile tile = Main.tile[cx + dx, floor - step];
					tile.HasTile = true;
					tile.TileType = TileID.GraniteBlock;
				}
			int index = WorldGen.PlaceChest(cx - 1, floor - 3, TileID.Containers, false, ContentSamples.ItemsByType[ItemID.GraniteChest].placeStyle);
			if (index >= 0) {
				int[] types = [ModContent.ItemType<AbyssalBeacon>(), ModContent.ItemType<VoidEssence>(), ItemID.HealingPotion, ItemID.SilverCoin];
				int[] stacks = [1, WorldGen.genRand.Next(8, 15), WorldGen.genRand.Next(3, 6), WorldGen.genRand.Next(30, 61)];
				for (int slot = 0; slot < types.Length; slot++) {
					Main.chest[index].item[slot].SetDefaults(types[slot]);
					Main.chest[index].item[slot].stack = stacks[slot];
				}
			}
			Doll(cx - 11, floor, ItemID.WoodHelmet, ItemID.WoodBreastplate, ItemID.None);
			Doll(cx + 10, floor, ItemID.None, ItemID.WoodBreastplate, ItemID.WoodGreaves);
			WorldGen.RangeFrame(cx - 15, floor - 13, cx + 15, floor + 3);
			WorldStructure.Sync(cx - 14, floor - 12, 29, 15, index, ContentSamples.ItemsByType[ItemID.GraniteChest].placeStyle);
		}

		// A display doll on the floor at (x, floor) dressed in the given pieces (ItemID.None leaves a slot bare).
		private static void Doll(int x, int floor, params int[] pieces) {
			if (!WorldGen.PlaceObject(x, floor, TileID.DisplayDoll, true, 0)) return;
			for (int dx = -1; dx <= 1; dx++)
				for (int dy = -3; dy <= 0; dy++) {
					Tile tile = Main.tile[x + dx, floor + dy];
					if (!tile.HasTile || tile.TileType != TileID.DisplayDoll || tile.TileFrameX % 36 != 0 || tile.TileFrameY != 0) continue;
					int id = Terraria.GameContent.Tile_Entities.TEDisplayDoll.Place(x + dx, floor + dy);
					if (id < 0 || TileEntity.ByID[id] is not Terraria.GameContent.Tile_Entities.TEDisplayDoll doll) return;
					// The doll keeps its armour in a private array: no public setter exists for placing it from code.
					var field = typeof(Terraria.GameContent.Tile_Entities.TEDisplayDoll).GetField("_items",
						System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
					if (field?.GetValue(doll) is Item[] items)
						for (int slot = 0; slot < pieces.Length && slot < items.Length; slot++)
							if (pieces[slot] != ItemID.None) items[slot].SetDefaults(pieces[slot]);
					return;
				}
		}
	}
}

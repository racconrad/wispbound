using Wispbound.Common.Systems.Structures;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Content.Tiles;

namespace Wispbound.Common.Systems.Fae
{
	public static class FaeGrottoWorldGen
	{
		public static void Generate(GenerationProgress progress, GameConfiguration configuration) {
			if (Main.netMode == NetmodeID.MultiplayerClient || Main.maxTilesX < 400 || Main.maxTilesY < 300)
				return;

			progress.Message = Language.GetTextValue("Mods.Wispbound.WorldGen.FaeGrottoes");
			int targetCount = WorldScale.Roll((2, 3), (3, 5), (5, 6));
			int top = Math.Max(80, (int)Main.rockLayer + 35);
			int bottom = Math.Min(Main.maxTilesY - 90, Main.UnderworldLayer - 70);
			if (bottom - top < 50) return;

			// Spread over the whole underground, one per band of the world.
			int leftBound = 300;
			int rightBound = Main.maxTilesX - 300;

			var placed = new List<Point>(targetCount);
			int bandWidth = (rightBound - leftBound) / targetCount;

			for (int slot = 0; slot < targetCount; slot++) {
				int bandLeft = leftBound + slot * bandWidth;
				int bandRight = slot == targetCount - 1 ? rightBound : bandLeft + bandWidth;
				TryPlaceInRange(bandLeft, bandRight, top, bottom, placed, 60);
			}

			int fallbackTries = 0;
			while (placed.Count < targetCount && fallbackTries++ < 180)
				TryPlaceInRange(leftBound, rightBound, top, bottom, placed, 1);

			ModContent.GetInstance<FaeGrottoSystem>().Mod.Logger.Info($"Structures, fae grottoes: {placed.Count}/{targetCount}");
		}

		private static bool TryPlaceInRange(int minX, int maxX, int top, int bottom, List<Point> placed, int attempts) {
			for (int attempt = 0; attempt < attempts; attempt++) {
				int rx = WorldGen.genRand.Next(20, 41);
				int ry = WorldGen.genRand.Next(12, Math.Min(21, rx * 2 / 3));
				int xMin = minX + rx;
				int xMax = maxX - rx;
				if (xMax <= xMin) continue;

				int cx = WorldGen.genRand.Next(xMin, xMax);
				int cy = WorldGen.genRand.Next(top + ry, bottom - ry);
				if (TooClose(cx, cy, placed, 220)) continue;

				Rectangle area = new Rectangle(cx - rx - 6, cy - ry - 6, (rx + 6) * 2, (ry + 6) * 2);
				if (!WorldGen.InWorld(area.Left, area.Top, 15) || !WorldGen.InWorld(area.Right, area.Bottom, 15))
					continue;
				if (!GenVars.structures.CanPlace(area) || ContainsForbidden(area) || TouchesSand(area))
					continue;

				FaeGrottoVariant variant = FaeGrottoSampler.SampleColumn(cx, cy);
				Point center = FaeGrottoBuilder.Build(cx, cy, rx, ry, variant);
				GenVars.structures.AddProtectedStructure(area);
				FaeGrottoSystem.RecordCenter(center);
				placed.Add(center);
				return true;
			}
			return false;
		}

		private static bool TooClose(int cx, int cy, List<Point> placed, int minDist) {
			int minSq = minDist * minDist;
			for (int i = 0; i < placed.Count; i++) {
				int dx = placed[i].X - cx;
				int dy = placed[i].Y - cy;
				if (dx * dx + dy * dy < minSq) return true;
			}
			return false;
		}

		// No grotto sits in or beside sand: it would fall in and break the stone shell.
		private static bool TouchesSand(Rectangle area) {
			area.Inflate(6, 6);
			for (int x = area.Left; x < area.Right; x++)
				for (int y = area.Top; y < area.Bottom; y++) {
					if (!WorldGen.InWorld(x, y, 2)) return true;
					Tile t = Main.tile[x, y];
					if (t.HasTile && (TileID.Sets.Conversion.Sand[t.TileType] || TileID.Sets.Conversion.Sandstone[t.TileType]
						|| TileID.Sets.Conversion.HardenedSand[t.TileType]))
						return true;
				}
			return false;
		}

		private static bool ContainsForbidden(Rectangle area) {
			int geode = TileID.Amethyst;
			int prism = TileID.Amethyst;

			for (int x = area.Left; x < area.Right; x++) {
				for (int y = area.Top; y < area.Bottom; y++) {
					Tile t = Main.tile[x, y];
					if (Main.wallDungeon[t.WallType] || t.WallType == WallID.LihzahrdBrickUnsafe || t.WallType == WallID.HiveUnsafe)
						return true;
					if (!t.HasTile) continue;
					ushort id = t.TileType;
					if (Main.tileDungeon[id] || TileID.Sets.BasicChest[id] || TileID.Sets.BasicDresser[id] ||
						id == TileID.LihzahrdBrick || id == TileID.Hive || id == TileID.Larva || id == TileID.HoneyBlock ||
						id == TileID.Ash || id == TileID.Hellstone || id == TileID.ObsidianBrick || id == TileID.HellstoneBrick ||
						id == TileID.ShadowOrbs || id == TileID.DemonAltar || id == TileID.ShimmerBlock ||
						id == geode || id == prism)
						return true;
				}
			}
			return false;
		}
	}
}

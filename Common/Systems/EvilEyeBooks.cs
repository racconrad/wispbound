using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles.Dungeon;

namespace Wispbound.Common.Systems;

// A few of the dungeon's books are the Evil Eye Tome, the way one of them is the Water Bolt.
public class EvilEyeBooks : ModSystem
{
	private const int WaterBoltFrame = 90;

	public override void PostWorldGen() {
		var books = new List<Point>();
		for (int x = 0; x < Main.maxTilesX; x++)
			for (int y = 0; y < Main.maxTilesY; y++) {
				Tile tile = Main.tile[x, y];
				if (tile.HasTile && tile.TileType == TileID.Books && tile.TileFrameX != WaterBoltFrame
					&& Main.wallDungeon[tile.WallType])
					books.Add(new Point(x, y));
			}

		int wanted = Math.Clamp(books.Count / 60, 1, 4), placed = 0, total = books.Count;
		while (placed < wanted && books.Count > 0) {
			int pick = WorldGen.genRand.Next(books.Count);
			Point at = books[pick];
			books.RemoveAt(pick);
			Tile tile = Main.tile[at.X, at.Y];
			tile.TileType = (ushort)ModContent.TileType<EvilEyeBook>();
			tile.TileFrameX = EvilEyeBook.Frame;
			tile.TileFrameY = 0;
			// Framing removes a book the game would not keep, so only survivors count.
			WorldGen.SquareTileFrame(at.X, at.Y);
			if (tile.HasTile) placed++;
		}
		Mod.Logger.Info($"Structures, evil eye books: {placed} of {total}");
	}
}

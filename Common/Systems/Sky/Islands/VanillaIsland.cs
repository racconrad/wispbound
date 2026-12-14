using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Sky.Islands;

// Removes the island the game built around one spot and hands back what its chest held.
internal static class VanillaIsland
{
	public static IslandLoot Remove(int x, int y) {
		var window = new Rectangle(x - 75, y - 40, 150, 95);
		var seen = new HashSet<Point>();
		var queue = new Queue<Point>();
		void Visit(int i, int j) {
			var at = new Point(i, j);
			if (window.Contains(at) && WorldGen.InWorld(i, j, 10) && Part(Main.tile[i, j]) && seen.Add(at)) queue.Enqueue(at);
		}

		// The island is whatever hangs together with its clouds; the dungeon and living trees are never part of it.
		for (int i = x - 30; i <= x + 30; i++)
			for (int j = y - 10; j <= y + 30; j++)
				if (WorldGen.InWorld(i, j, 10) && Main.tile[i, j].HasTile
					&& Main.tile[i, j].TileType is TileID.Cloud or TileID.RainCloud or TileID.SnowCloud) Visit(i, j);
		while (queue.Count > 0) {
			Point at = queue.Dequeue();
			for (int i = -1; i <= 1; i++)
				for (int j = -1; j <= 1; j++) Visit(at.X + i, at.Y + j);
		}

		IslandLoot loot = null;
		for (int i = 0; i < Main.maxChests; i++) {
			Chest chest = Main.chest[i];
			if (chest == null || !seen.Contains(new Point(chest.x, chest.y))) continue;
			loot ??= IslandLoot.Take(chest);
			Main.chest[i] = null;
		}
		foreach (Point at in seen) Main.tile[at.X, at.Y].ClearEverything();
		return loot;
	}

	private static bool Part(Tile tile) {
		if (!tile.HasTile) return tile.WallType != WallID.None && !Main.wallDungeon[tile.WallType] || tile.LiquidAmount > 0;
		return !Main.tileDungeon[tile.TileType] && tile.TileType is not (TileID.LivingWood or TileID.LeafBlock);
	}
}

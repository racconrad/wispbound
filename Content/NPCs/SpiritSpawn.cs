using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;

namespace Wispbound.Content.NPCs
{
	internal static class SpiritSpawn
	{
		// Tree tiles counted around the player; big forests clear this, sparse trees do not.
		private const int MinTreeTiles = 30;

		public static bool InBigForest(NPCSpawnInfo info) {
			return info.Player.ZoneOverworldHeight
				&& !info.PlayerSafe
				&& !info.PlayerInTown
				&& !info.Water
				&& !info.Invasion
				&& (SpiritVeilSystem.VeilActive || (info.Player.ZoneForest && HasEnoughTrees(info.Player)));
		}

		private static bool HasEnoughTrees(Player player) {
			if (!Main.dedServ)
				return Main.SceneMetrics.GetTileCount(TileID.Trees) >= MinTreeTiles;

			// SceneMetrics only updates on clients; scan a local window on dedicated servers.
			int cx = (int)(player.Center.X / 16f);
			int cy = (int)(player.Center.Y / 16f);
			int minX = Math.Max(2, cx - 50);
			int maxX = Math.Min(Main.maxTilesX - 3, cx + 50);
			int minY = Math.Max(2, cy - 32);
			int maxY = Math.Min(Main.maxTilesY - 3, cy + 20);
			int count = 0;
			for (int x = minX; x <= maxX; x++) {
				for (int y = minY; y <= maxY; y++) {
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == TileID.Trees && ++count >= MinTreeTiles)
						return true;
				}
			}
			return false;
		}
	}
}

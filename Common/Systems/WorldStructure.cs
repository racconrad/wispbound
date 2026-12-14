using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems
{
	internal static class WorldStructure
	{
		internal static bool ContainsProtectedTiles(Rectangle area) {
			for (int x = area.Left; x < area.Right; x++) {
				for (int y = area.Top; y < area.Bottom; y++) {
					Tile tile = Main.tile[x, y];
					if (Main.wallDungeon[tile.WallType] || tile.HasTile && (Main.tileDungeon[tile.TileType] ||
						TileID.Sets.BasicChest[tile.TileType] || TileID.Sets.BasicDresser[tile.TileType])) return true;
				}
			}
			return false;
		}

		internal static void Sync(int x, int y, int width, int height, int chestIndex, int style) {
			if (WorldGen.gen || Main.netMode != NetmodeID.Server) return;
			NetMessage.SendTileSquare(-1, x, y, width, height);
			if (chestIndex < 0) return;
			Chest chest = Main.chest[chestIndex];
			// ChestUpdates places at the bottom-left; Chest stores the top-left.
			NetMessage.SendData(MessageID.ChestUpdates, number: 0, number2: chest.x, number3: chest.y + 1,
				number4: style, number5: chestIndex);
		}
	}
}

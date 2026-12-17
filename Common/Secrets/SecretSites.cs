using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Secrets;

internal static class SecretSites
{
	public static bool Dry(Rectangle area) {
		area.Inflate(4, 4);
		for (int i = area.Left; i < area.Right; i++)
			for (int j = area.Top; j < area.Bottom; j++)
				if (Main.tile[i, j].LiquidAmount > 0) return false;
		return true;
	}

	// Never cuts into the dungeon, the temple, other structures, anything holding a chest or the foot of a tree.
	public static bool Safe(Rectangle area) {
		if (GenVars.structures != null && !GenVars.structures.CanPlace(area, 4)) return false;
		for (int i = area.Left; i < area.Right; i++)
			for (int j = area.Top - 2; j < area.Bottom; j++) {
				if (!WorldGen.InWorld(i, j, 20)) return false;
				Tile tile = Main.tile[i, j];
				if (Main.wallDungeon[tile.WallType] || tile.WallType == WallID.LihzahrdBrickUnsafe) return false;
				if (tile.HasTile && (Main.tileContainer[tile.TileType] || tile.TileType is TileID.LihzahrdBrick or TileID.DemonAltar
					or TileID.ShimmerBlock || TileID.Sets.IsATreeTrunk[tile.TileType])) return false;
			}
		return true;
	}
}

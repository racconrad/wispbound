using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Structures;

// A small extra hive in the jungle: a honey-filled shell with a chest on a ledge, and no larva.
internal static class HiveNest
{
	public static bool TryBuild(Rectangle search) {
		const int rx = 14, ry = 10;
		int x = WorldGen.genRand.Next(search.Left, search.Right), y = WorldGen.genRand.Next(search.Top, search.Bottom);
		if (!WorldGen.InWorld(x, y, 40) || !Main.tile[x, y].HasTile || Main.tile[x, y].TileType != TileID.JungleGrass) return false;
		Rectangle area = new(x - rx, y - ry, rx * 2 + 1, ry * 2 + 1);
		if (!StructureBuilder.Free(area)) return false;

		for (int dx = -rx; dx <= rx; dx++)
			for (int dy = -ry; dy <= ry; dy++) {
				float d = dx * dx / (float)(rx * rx) + dy * dy / (float)(ry * ry);
				if (d > 1f) continue;
				Tile tile = Main.tile[x + dx, y + dy];
				tile.ClearEverything();
				tile.WallType = WallID.HiveUnsafe;
				if (d > 0.62f) WorldGen.PlaceTile(x + dx, y + dy, TileID.Hive, true, true);
				else if (dy > 3) {
					tile.LiquidType = LiquidID.Honey;
					tile.LiquidAmount = 255;
				}
			}
		for (int dx = -4; dx <= 4; dx++) WorldGen.PlaceTile(x + dx, y + 1, TileID.Hive, true, true);
		StructureBuilder.Chest(x, y, ItemID.HoneyChest);
		// Honey drips off the ceiling.
		for (int dx = -rx; dx <= rx; dx += 2)
			for (int dy = -ry + 1; dy < 0; dy++)
				if (!Main.tile[x + dx, y + dy].HasTile && Main.tile[x + dx, y + dy - 1].HasTile) {
					WorldGen.PlaceTight(x + dx, y + dy);
					break;
				}
		WorldGen.RangeFrame(area.Left - 1, area.Top - 1, area.Right + 1, area.Bottom + 1);
		GenVars.structures.AddProtectedStructure(area, 6);
		return true;
	}
}

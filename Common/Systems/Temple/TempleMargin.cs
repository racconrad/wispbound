using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Hollows uneven pockets around the temple, so its walls read against open space instead of packed mud.</summary>
internal static class TempleMargin
{
	private const int Deepest = 7;

	public static void Clear(TempleMaze maze) {
		Rectangle area = maze.Area;
		area.Inflate(Deepest, Deepest);
		for (int x = area.X; x < area.Right; x++)
			for (int y = area.Y; y < area.Bottom; y++) {
				if (!Natural(x, y) || !NearBrick(x, y, 3 + (x / 14 * 7 + y / 11 * 13) % 5))
					continue;
				Tile above = Main.tile[x, y - 1];
				// Never pull the floor out from under a chest or anything else standing on it.
				if (above.HasTile && Main.tileFrameImportant[above.TileType] && !Growth(above.TileType)
					|| StructureRooms.At(new Vector2(x, y) * 16f) != null)
					continue;
				Tile tile = Main.tile[x, y];
				tile.ClearTile();
				tile.LiquidAmount = 0;
				if (above.HasTile && Main.tileSand[above.TileType])
					above.TileType = TileID.Mud;
			}
	}

	private static bool Growth(ushort type) => type is TileID.JunglePlants or TileID.JunglePlants2
		or TileID.JungleVines or TileID.Vines or TileID.Plants or TileID.PlantDetritus;

	private static bool Natural(int x, int y) {
		Tile tile = Main.tile[x, y];
		return tile.HasTile && (Growth(tile.TileType) || Main.tileSand[tile.TileType] || tile.TileType is TileID.Mud
			or TileID.JungleGrass or TileID.Stone or TileID.Dirt or TileID.Silt or TileID.Slush or TileID.ClayBlock
			or TileID.Grass);
	}

	private static bool NearBrick(int x, int y, int reach) {
		for (int dx = -reach; dx <= reach; dx++)
			for (int dy = -reach; dy <= reach; dy++)
				if (Main.tile[x + dx, y + dy].HasTile && Main.tile[x + dx, y + dy].TileType == TileID.LihzahrdBrick)
					return true;
		return false;
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Traps every room shares: darts set off from the floor, spikes overhead and hidden spike pits.</summary>
internal static class DungeonTraps
{
	public static void Arm(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		Darts(brush, room.X + 12, room.X - 1, floor, true);
		Darts(brush, room.Right - 13, room.Right, floor, false);
		// Spikes under the roof, in short runs.
		for (int x = room.X + 4; x < room.Right - 4; x++) {
			if ((x - room.X) % 15 >= 3)
				continue;
			int y = room.Y;
			while (y < floor - 8 && Main.tile[x, y].HasTile)
				y++;
			if (y < floor - 8 && !Main.tile[x, y].HasTile)
				brush.Solid(x, y, TileID.Spikes);
		}
		// A cracked floor over spikes, only where nothing stands on it.
		foreach (int left in new[] { room.X + room.Width / 4, room.Right - room.Width / 4 - 4 })
			Pit(brush, left, floor);
	}

	private static void Darts(AnnexBrush brush, int plate, int wall, int floor, bool facesRight) {
		Tile source = Main.tile[wall, floor - 2];
		if (!source.HasTile || source.TileType != brush.Brick || Main.tile[plate, floor - 1].HasTile
			|| !WorldGen.SolidTile(plate, floor))
			return;
		brush.Put(plate, floor - 1, ItemID.GrayPressurePlate);
		source.TileType = TileID.Traps;
		source.TileFrameX = (short)(facesRight ? 18 : 0);
		source.TileFrameY = 0;
		brush.Wire(plate, floor - 1);
		for (int x = Math.Min(plate, wall); x <= Math.Max(plate, wall); x++)
			brush.Wire(x, floor);
		brush.Wire(wall, floor - 1);
		brush.Wire(wall, floor - 2);
	}

	private static void Pit(AnnexBrush brush, int left, int floor) {
		for (int x = left; x < left + 4; x++)
			if (Main.tile[x, floor - 1].HasTile || Main.tile[x, floor].TileType != brush.Brick || Main.tile[x, floor].RedWire)
				return;
		for (int x = left; x < left + 4; x++) {
			brush.Solid(x, floor, brush.Cracked);
			brush.Solid(x, floor + 1, TileID.Spikes);
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>A level tunnel from a room to a dungeon passage, walled off with cracked brick when the room is secret.</summary>
internal static class DungeonPassage
{
	private const int Height = 5, Plug = 4;

	public static Rectangle Open(AnnexBrush brush, Rectangle room, Point passage, bool secret) {
		int step = passage.X < room.X ? -1 : 1;
		int start = step < 0 ? room.X - 1 : room.Right;
		int floor = room.Bottom;

		for (int x = start; x != passage.X + step; x += step) {
			if (!WorldGen.InWorld(x, floor, 10))
				break;
			// At the room's own mouth, so no passage crossing the tunnel gets around it.
			bool plug = secret && Math.Abs(x - start) < Plug;
			for (int y = floor - Height - 2; y <= floor + 1; y++) {
				Tile tile = Main.tile[x, y];
				if (DungeonRooms.Protected(tile))
					continue;
				bool inside = y >= floor - Height && y < floor;
				if (inside && plug)
					brush.Solid(x, y, brush.Cracked);
				else if (inside) {
					brush.Air(x, y);
					tile.WallType = brush.Wall;
				}
				else if (!Main.wallDungeon[tile.WallType])
					brush.Solid(x, y, brush.Brick);
			}
		}
		var tunnel = new Rectangle(Math.Min(start, passage.X), floor - Height - 2, Math.Abs(passage.X - start) + 1, Height + 4);
		WorldGen.RangeFrame(tunnel.X - 2, tunnel.Y - 2, tunnel.Right + 2, tunnel.Bottom + 1);
		return tunnel;
	}
}

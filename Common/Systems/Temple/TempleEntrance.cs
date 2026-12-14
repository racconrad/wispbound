using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The one way in from the jungle: a columned portico and a door only the temple key opens.</summary>
internal static class TempleEntrance
{
	private const int Shell = 6, Porch = 18, Height = 10;

	public static void Carve(TempleMaze maze) {
		Rectangle cell = maze.Cell(maze.Entry.X, maze.Entry.Y);
		int step = maze.EntersFromRight ? 1 : -1, start = maze.EntersFromRight ? cell.Right : cell.X - 1;
		int edge = start + step * Shell, floor = cell.Bottom;
		for (int i = 0; i < Porch; i++)
			Portico(edge + step * i, floor, i);
		for (int x = start; x != edge; x += step)
			for (int y = floor - 3; y < floor; y++)
				TempleBrush.Air(x, y);
		int door = start + step * (Shell / 2);
		for (int y = 0; y < 3; y++) {
			TempleBrush.Brick(door, floor - 3 + y, TileID.ClosedDoor);
			Tile tile = Main.tile[door, floor - 3 + y];
			tile.TileFrameX = 0;
			// Style 11 is the lihzahrd door that only the temple key opens.
			tile.TileFrameY = (short)(594 + y * 18);
		}
		TempleBrush.Put(edge + step * 6, floor - 1, ItemID.LihzahrdGuardianStatue);
	}

	// One column of the porch: floor, open air, pillars half way and at the far end, and the lintel.
	private static void Portico(int x, int floor, int i) {
		for (int y = floor - Height; y < floor; y++) {
			Tile tile = Main.tile[x, y];
			tile.ClearTile();
			tile.LiquidAmount = 0;
		}
		for (int y = floor - Height; y < floor - Height + 2; y++)
			TempleBrush.Brick(x, y);
		if (i is 9 or 10 or 16 or 17)
			for (int y = floor - Height + 2; y < floor; y++)
				TempleBrush.Column(x, y);
		for (int y = floor; y < floor + 3; y++)
			TempleBrush.Brick(x, y);
		WorldGen.paintTile(x, floor - Height, PaintID.YellowPaint);
		WorldGen.paintTile(x, floor, PaintID.BrownPaint);
	}
}

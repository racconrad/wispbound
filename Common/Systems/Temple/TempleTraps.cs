using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Arms the labyrinth: darts and flame from closed walls, spiked balls from above, stakes underfoot.</summary>
internal static partial class TempleTraps
{
	// Trap styles, one row of the sheet each.
	private const int SuperDart = 1, Flame = 2, SpikyBall = 3;

	public static void Arm(TempleMaze maze) {
		ArmRooms();
		ArmSanctum();
		for (int column = 0; column < maze.Columns; column++)
			for (int row = 0; row < maze.Rows; row++)
				if (maze.Trappable(column, row))
					Cell(maze, column, row);
	}

	// Every corridor cell is trapped at least twice.
	private static void Cell(TempleMaze maze, int column, int row) {
		Rectangle cell = maze.Cell(column, row);
		bool wallLeft = column == 0 || !maze.OpenRight[column - 1, row];
		bool wallRight = !maze.OpenRight[column, row];
		bool ceiling = row == 0 || !maze.OpenDown[column, row - 1];
		bool floored = !maze.OpenDown[column, row];
		var kinds = new System.Collections.Generic.List<int>();
		if (wallLeft || wallRight) kinds.Add(0);
		if (ceiling) kinds.Add(1);
		if (floored) kinds.Add(2);
		if (ceiling) kinds.Add(3);
		for (int left = WorldGen.genRand.NextBool(3) ? 3 : 2; left > 0 && kinds.Count > 0; left--) {
			int pick = WorldGen.genRand.Next(kinds.Count), kind = kinds[pick];
			kinds.RemoveAt(pick);
			if (kind == 0)
				Wall(cell, wallLeft ? cell.X - 1 : cell.Right, wallLeft, WorldGen.genRand.NextBool() ? SuperDart : Flame);
			else if (kind is 1 or 3)
				Ceiling(cell, cell.X + (kind == 1 ? 6 : 1));
			else
				for (int x = cell.Right - 4; x < cell.Right; x++)
					TempleBrush.Brick(x, cell.Bottom - 1, TileID.WoodenSpikes);
		}
	}

	private static void Wall(Rectangle cell, int x, bool facesRight, int style) {
		int plate = cell.X + 3, floor = cell.Bottom - 1, row = floor - 1;
		Place(x, row, style, facesRight);
		Plate(plate, floor);
		for (int i = System.Math.Min(plate, x); i <= System.Math.Max(plate, x); i++)
			Wire(i, floor);
		Wire(x, row);
	}

	private static void Ceiling(Rectangle cell, int plate) {
		int floor = cell.Bottom - 1, top = cell.Y - 1;
		Place(plate, top, SpikyBall, false);
		Plate(plate, floor);
		for (int y = top; y <= floor; y++)
			Wire(plate, y);
	}

	private static void Place(int x, int y, int style, bool facesRight) {
		TempleBrush.Brick(x, y, TileID.Traps);
		Tile tile = Main.tile[x, y];
		tile.TileFrameX = (short)(facesRight ? 18 : 0);
		tile.TileFrameY = (short)(style * 18);
	}

	private static void Plate(int x, int y) {
		Tile here = Main.tile[x, y];
		here.ClearTile();
		Tile below = Main.tile[x, y + 1];
		if (!below.HasTile)
			TempleBrush.Brick(x, y + 1);
		TempleBrush.Put(x, y, ItemID.LihzahrdPressurePlate);
	}

	private static void Wire(int x, int y) {
		Tile tile = Main.tile[x, y];
		tile.RedWire = true;
	}
}

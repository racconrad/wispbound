using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>A temple of lihzahrd cells around a central sanctum: one path to anywhere, many that lead nowhere.</summary>
internal sealed partial class TempleMaze
{
	public const int CellWidth = 12, CellHeight = 9;
	private const int Shell = 6, Wall = 3, StepX = CellWidth + Wall, StepY = CellHeight + Wall;
	private const int Sanctum = -1, Stone = -2;

	public readonly int Columns, Rows;
	public Rectangle Area { get; }
	// Open sides of each cell, to know where a trap has a wall to sit in.
	public readonly bool[,] OpenRight, OpenDown;
	// Zero for a corridor cell, the two constants above, otherwise the room it belongs to.
	private readonly int[,] owner;

	private TempleMaze(Rectangle area, int columns, int rows) {
		(Area, Columns, Rows) = (area, columns, rows);
		OpenRight = new bool[columns, rows];
		OpenDown = new bool[columns, rows];
		owner = new int[columns, rows];
	}

	/// <summary>A maze large enough to swallow the vanilla temple whole.</summary>
	public static TempleMaze Around(Rectangle temple) {
		int columns = Math.Max(25, temple.Width / StepX + 4) | 1, rows = Math.Max(19, temple.Height / StepY + 2) | 1;
		int width = Shell * 2 + columns * StepX - Wall, height = Shell * 2 + rows * StepY - Wall;
		int x = Math.Clamp(temple.Center.X - width / 2, 60, Main.maxTilesX - 60 - width);
		int y = Math.Clamp(temple.Center.Y - height / 2, (int)Main.worldSurface + 40, Main.UnderworldLayer - 30 - height);
		return new TempleMaze(new Rectangle(x, y, width, height), columns, rows);
	}

	public Rectangle Cell(int column, int row) =>
		new(Area.X + Shell + column * StepX, Area.Y + Shell + row * StepY, CellWidth, CellHeight);

	public bool EntersFromRight => Area.Center.X < Main.maxTilesX / 2;

	// At the foot of the temple, where every outline is at its widest.
	public Point Entry => new(EntersFromRight ? Columns - 1 : 0, Rows - 2);

	/// <summary>Plain corridor cells, the only ones that take traps.</summary>
	public bool Trappable(int column, int row) => owner[column, row] == 0 && new Point(column, row) != Entry;

	public void Build() {
		ChooseLayout();
		Raise();
		TempleSanctum.Reserve(this);
		SealPockets();
		TempleChambers.Reserve(this);
		Walk();
		TempleChambers.Carve(this);
		TempleSanctum.Carve(this);
		TempleEntrance.Carve(this);
	}

	private void Raise() {
		// Whatever the old temple left outside the new outline goes back to the jungle.
		for (int x = Area.X; x < Area.Right; x++)
			for (int y = Area.Y; y < Area.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				if (tile.WallType != WallID.LihzahrdBrickUnsafe && !(tile.HasTile && tile.TileType == TileID.LihzahrdBrick))
					continue;
				tile.ClearEverything();
				tile.WallType = WallID.MudUnsafe;
				TempleBrush.Brick(x, y, TileID.Mud);
			}
		for (int column = 0; column < Columns; column++)
			for (int row = 0; row < Rows; row++) {
				if (!InOutline(column, row)) {
					owner[column, row] = Stone;
					continue;
				}
				Rectangle block = Cell(column, row);
				block.Inflate(Shell, Shell);
				for (int x = block.X; x < block.Right; x++)
					for (int y = block.Y; y < block.Bottom; y++) {
						Tile tile = Main.tile[x, y];
						tile.ClearEverything();
						tile.WallType = WallID.LihzahrdBrickUnsafe;
						TempleBrush.Brick(x, y);
					}
			}
		for (int i = 0; i < Main.maxChests; i++)
			if (Main.chest[i] is { } chest && Area.Contains(chest.x, chest.y)
				&& !(Main.tile[chest.x, chest.y].HasTile && Main.tileContainer[Main.tile[chest.x, chest.y].TileType]))
				Main.chest[i] = null;
	}

	public void Hollow(Rectangle room) {
		for (int x = room.X; x < room.Right; x++)
			for (int y = room.Y; y < room.Bottom; y++)
				TempleBrush.Air(x, y);
	}
}

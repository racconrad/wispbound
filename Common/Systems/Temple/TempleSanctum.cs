using Microsoft.Xna.Framework;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The boss room at the heart of the temple, reached only through its sealed antechamber.</summary>
internal static class TempleSanctum
{
	private const int Across = 7, Down = 5;
	public const int GateLength = 3;

	private static Point Corner(TempleMaze maze) => new((maze.Columns - Across) / 2, (maze.Rows - Down) / 2);

	/// <summary>Cells the outline must hold, so the sanctum never cuts the temple in two.</summary>
	public static bool Shelters(TempleMaze maze, int column, int row) {
		Point corner = Corner(maze);
		return column >= corner.X - 3 && column <= corner.X + Across + 1 && row >= corner.Y - 2 && row <= corner.Y + Down + 1;
	}

	public static void Reserve(TempleMaze maze) {
		Point corner = Corner(maze);
		for (int column = corner.X - 1; column < corner.X + Across; column++)
			for (int row = corner.Y; row < corner.Y + Down; row++)
				maze.Claim(column, row, -1);
	}

	public static void Carve(TempleMaze maze) {
		Point corner = Corner(maze);
		int gateRow = corner.Y + Down - 1;
		Rectangle room = Rectangle.Union(maze.Cell(corner.X, corner.Y), maze.Cell(corner.X + Across - 1, corner.Y + Down - 1));
		Rectangle antechamber = maze.Cell(corner.X - 1, gateRow);
		maze.Hollow(room);
		maze.Hollow(antechamber);
		maze.Open(new Point(corner.X - 2, gateRow), new Point(corner.X - 1, gateRow));
		maze.Hollow(new Rectangle(antechamber.Right, antechamber.Y, GateLength, TempleMaze.CellHeight));
		TempleSanctumLooks.Dress(room, antechamber);
		StructureRooms.Add(RoomKind.Sanctum,
			new Rectangle(room.X - GateLength, room.Y, room.Width + GateLength, room.Height));
	}
}

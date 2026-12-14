using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The rooms hidden in the labyrinth: two key hoards and a random spread of the rest.</summary>
internal static partial class TempleChambers
{
	private static readonly System.Collections.Generic.List<(RoomKind kind, Point corner)> rooms = [];

	private static readonly RoomKind[] Extras = [RoomKind.SunShrine, RoomKind.Offering, RoomKind.Vault,
		RoomKind.Workshop, RoomKind.Prison, RoomKind.Garden];

	public static void Reserve(TempleMaze maze) {
		rooms.Clear();
		// One key near the summit, the other in the depths on the far side from the door.
		int far = maze.EntersFromRight ? 0 : maze.Columns / 2, third = maze.Rows / 3;
		Require(maze, RoomKind.SunKeyHoard, 0, maze.Columns - 1, 0, third);
		Require(maze, RoomKind.MoonKeyHoard, far, maze.Columns / 2, maze.Rows - 1 - third, third);
		int first = WorldGen.genRand.Next(Extras.Length);
		for (int i = 0; i < maze.Columns * maze.Rows / 90; i++)
			Claim(maze, Extras[(first + i) % Extras.Length], 0, maze.Columns - 1, 0, maze.Rows - 1);
	}

	// A key room must exist, wherever it ends up.
	private static void Require(TempleMaze maze, RoomKind kind, int left, int width, int top, int height) {
		if (!Claim(maze, kind, left, width, top, height))
			Claim(maze, kind, 0, maze.Columns - 1, 0, maze.Rows - 1);
	}

	private static bool Claim(TempleMaze maze, RoomKind kind, int left, int width, int top, int height) {
		for (int attempt = 0; attempt < 2000; attempt++) {
			var corner = new Point(left + WorldGen.genRand.Next(width), top + WorldGen.genRand.Next(height));
			if (!Clear(maze, corner))
				continue;
			rooms.Add((kind, corner));
			for (int x = 0; x < 2; x++)
				for (int y = 0; y < 2; y++)
					maze.Claim(corner.X + x, corner.Y + y, rooms.Count);
			return true;
		}
		return false;
	}

	// A free cell of margin keeps rooms from merging into one another.
	private static bool Clear(TempleMaze maze, Point corner) {
		for (int x = Math.Max(0, corner.X - 1); x <= Math.Min(maze.Columns - 1, corner.X + 2); x++)
			for (int y = Math.Max(0, corner.Y - 1); y <= Math.Min(maze.Rows - 1, corner.Y + 2); y++)
				if (!maze.Free(x, y))
					return false;
		return corner.X + 1 < maze.Columns && corner.Y + 1 < maze.Rows;
	}

	public static void Carve(TempleMaze maze) {
		foreach ((RoomKind kind, Point corner) in rooms) {
			for (int x = 0; x < 2; x++)
				for (int y = 0; y < 2; y++) {
					if (x == 0)
						maze.OpenRight[corner.X, corner.Y + y] = true;
					if (y == 0)
						maze.OpenDown[corner.X + x, corner.Y] = true;
				}
			Rectangle room = Rectangle.Union(maze.Cell(corner.X, corner.Y), maze.Cell(corner.X + 1, corner.Y + 1));
			maze.Hollow(room);
			maze.OpenRoom(corner);
			// Two ledges, six tiles apart.
			for (int x = room.X + 1; x < room.Right - 1; x++) {
				TempleBrush.Platform(x, room.Bottom - 6);
				TempleBrush.Platform(x, room.Bottom - 12);
			}
			Dress(kind, room);
			StructureRooms.Add(kind, room);
		}
	}
}

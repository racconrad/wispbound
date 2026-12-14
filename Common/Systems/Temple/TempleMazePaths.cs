using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Systems.Temple;

internal sealed partial class TempleMaze
{
	private static readonly Point[] Steps = [new(1, 0), new(-1, 0), new(0, 1), new(0, -1)];

	private bool Inside(Point cell) => cell.X >= 0 && cell.X < Columns && cell.Y >= 0 && cell.Y < Rows;

	public bool Free(int column, int row) => owner[column, row] == 0;

	public void Claim(int column, int row, int id) => owner[column, row] = id;

	// Rooms go only where the door can reach, and they keep a free ring, so they never cut anything off.
	private void SealPockets() {
		var reached = new HashSet<Point> { Entry };
		var queue = new Queue<Point>();
		queue.Enqueue(Entry);
		while (queue.Count > 0) {
			Point here = queue.Dequeue();
			foreach (Point step in Steps) {
				var to = new Point(here.X + step.X, here.Y + step.Y);
				if (Inside(to) && owner[to.X, to.Y] == 0 && reached.Add(to))
					queue.Enqueue(to);
			}
		}
		for (int column = 0; column < Columns; column++)
			for (int row = 0; row < Rows; row++)
				if (owner[column, row] == 0 && !reached.Contains(new Point(column, row)))
					owner[column, row] = Stone;
	}

	// A growing tree over the corridor cells: no loops, so every wrong turn ends in a wall.
	private void Walk() {
		var seen = new bool[Columns, Rows];
		var grown = new List<Point> { Entry };
		seen[Entry.X, Entry.Y] = true;
		while (grown.Count > 0) {
			int index = WorldGen.genRand.NextFloat() < persistence ? grown.Count - 1 : WorldGen.genRand.Next(grown.Count);
			Point here = grown[index];
			var next = new List<Point>();
			foreach (Point step in Steps) {
				var to = new Point(here.X + step.X, here.Y + step.Y);
				if (Inside(to) && !seen[to.X, to.Y] && owner[to.X, to.Y] == 0)
					next.Add(to);
			}
			if (next.Count == 0) {
				grown.RemoveAt(index);
				continue;
			}
			if (WorldGen.genRand.NextFloat() < sideways && next.Exists(c => c.Y == here.Y))
				next.RemoveAll(c => c.Y != here.Y);
			Point pick = next[WorldGen.genRand.Next(next.Count)];
			Open(here, pick);
			seen[pick.X, pick.Y] = true;
			grown.Add(pick);
		}
		for (int column = 0; column < Columns; column++)
			for (int row = 0; row < Rows; row++) {
				if (owner[column, row] != 0)
					continue;
				if (seen[column, row])
					Hollow(Cell(column, row));
				else
					owner[column, row] = Stone;
			}
	}

	/// <summary>Gives a room its single doorway, onto one of the corridors around it.</summary>
	public void OpenRoom(Point corner) {
		var doors = new List<(Point inside, Point outside)>();
		for (int x = 0; x < 2; x++)
			for (int y = 0; y < 2; y++) {
				var from = new Point(corner.X + x, corner.Y + y);
				foreach (Point step in Steps) {
					var to = new Point(from.X + step.X, from.Y + step.Y);
					if (Inside(to) && owner[to.X, to.Y] == 0 && to != Entry)
						doors.Add((from, to));
				}
			}
		if (doors.Count == 0)
			return;
		(Point inside, Point outside) = doors[WorldGen.genRand.Next(doors.Count)];
		Open(inside, outside);
	}

	/// <summary>Joins two neighbouring cells.</summary>
	public void Open(Point a, Point b) {
		Point first = a.X < b.X || a.Y < b.Y ? a : b;
		Rectangle cell = Cell(first.X, first.Y);
		if (a.Y == b.Y) {
			OpenRight[first.X, first.Y] = true;
			Hollow(new Rectangle(cell.Right, cell.Y, Wall, CellHeight));
			return;
		}
		OpenDown[first.X, first.Y] = true;
		var shaft = new Rectangle(cell.X + 3, cell.Bottom, 6, Wall);
		Hollow(shaft);
		// Three steps four tiles apart, from the upper floor down into the lower cell.
		for (int x = shaft.X; x < shaft.Right; x++)
			for (int step = 0; step < 3; step++)
				TempleBrush.Platform(x, cell.Bottom + step * 4);
	}
}

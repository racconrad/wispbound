using System;
using System.Collections.Generic;

namespace Wispbound.Common.GlobalNPCs.Temple;

// Breadth-first search over the tiles for a creature that walks, jumps and drops, or flies.
// Free of game types so it can be tested on a drawn map.
internal static class TemplePath
{
	private const int ReachX = 45, ReachY = 40, Drift = 4;
	private static readonly (int, int)[] Straight = [(-1, 0), (1, 0), (0, -1), (0, 1)];
	private static readonly (int, int)[] Steps = [.. Straight, (-1, -1), (1, -1), (-1, 1), (1, 1)];

	/// <summary>
	/// Cells from the one after the start to the goal, or null. A cell is the creature's lower left tile.
	/// jump is how many tiles it can rise from a floor; 0 means it flies.
	/// With stairs it steps diagonally from floor to floor and would rather do that than jump.
	/// </summary>
	public static List<(int X, int Y)> Find((int X, int Y) start, (int X, int Y) goal, int width, int height, int jump,
		Func<int, int, bool> solid, Func<int, int, bool> floor, bool stairs = false) {
		var nodes = new List<(int X, int Y, int Rise, int Parent)> { (start.X, start.Y, 0, -1) };
		var best = new Dictionary<(int, int), int> { [start] = 0 };
		// Cheapest first, then oldest first; without stairs every step costs the same.
		var open = new PriorityQueue<int, (int Cost, int Order)>();
		open.Enqueue(0, (0, 0));
		while (open.TryDequeue(out int head, out (int Cost, int Order) at)) {
			(int x, int y, int rise, _) = nodes[head];
			if (Math.Abs(x - goal.X) <= 1 && Math.Abs(y - goal.Y) <= 1) return Trace(nodes, head);
			foreach ((int dx, int dy) in stairs ? Steps : Straight) {
				int nx = x + dx, ny = y + dy;
				if (dx != 0 && dy != 0 && !(Stands(x, y) && Stands(nx, ny))) continue;
				if (Math.Abs(nx - start.X) > ReachX || Math.Abs(ny - start.Y) > ReachY || !Fits(nx, ny)) continue;
				int next = 0;
				if (jump > 0 && !Stands(nx, ny)) {
					if (dy < 0 && rise >= jump) continue;
					// Falling spends the jump: nothing rises again before it lands.
					next = dy > 0 ? Math.Max(rise, jump) : rise + 1;
					if (next > jump + Drift && dy == 0) continue;
				}
				if (best.TryGetValue((nx, ny), out int known) && known <= next) continue;
				best[(nx, ny)] = next;
				nodes.Add((nx, ny, next, head));
				int cost = stairs && !Stands(nx, ny) ? 3 : 1;
				open.Enqueue(nodes.Count - 1, (at.Cost + cost, nodes.Count - 1));
			}
		}
		return null;

		bool Fits(int x, int y) {
			for (int i = 0; i < width; i++)
				for (int j = 0; j < height; j++)
					if (solid(x + i, y - j)) return false;
			return true;
		}

		bool Stands(int x, int y) {
			for (int i = 0; i < width; i++)
				if (floor(x + i, y + 1)) return true;
			return false;
		}
	}

	private static List<(int X, int Y)> Trace(List<(int X, int Y, int Rise, int Parent)> nodes, int at) {
		var path = new List<(int X, int Y)>();
		for (; nodes[at].Parent >= 0; at = nodes[at].Parent) path.Add((nodes[at].X, nodes[at].Y));
		path.Reverse();
		return path;
	}
}

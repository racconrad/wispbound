using System;
using System.Collections.Generic;

namespace Wispbound.Common.Town.Routines;

// A place to stand on the way, and how many tiles a hop to it rises above both ends.
internal readonly record struct Leg(int X, int Y, int Hop);

// Free of game types so it can be tested on a drawn map.
internal static class TownLegs
{
	public static List<Leg> From((int X, int Y) start, List<(int X, int Y)> path, Func<int, int, bool> floor) {
		var legs = new List<Leg>();
		(int x, int y) = start;
		int top = y;
		for (int i = 0; i < path.Count; i++) {
			(int nx, int ny) = path[i];
			top = Math.Min(top, ny);
			if (i < path.Count - 1 && !floor(nx, ny + 1)) continue;
			legs.Add(new(nx, ny, Math.Max(0, Math.Min(y, ny) - top)));
			(x, y, top) = (nx, ny, ny);
		}
		return legs;
	}
}

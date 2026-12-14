using System;

namespace Wispbound.Common.Systems.Sky;

// One ruin plan: crescent rings (outer disc minus inner disc, with wedge gaps), broken floors, snapped pillars,
// cloud banks, loose islets and three 2x2 chests. Chest 1 always holds the Crystal Egg.
internal sealed record Ring(double Cx, double Cy, double R, double Ix, double Iy, double Ir, (double From, double To)[] Breaks);
internal sealed record FloorPlan(int Row, int X0, int X1, bool Bounded, double Threshold, bool Under);
internal sealed record TemplePlan(string Name, Ring[] Rings, FloorPlan[] Floors, (int X, int Base, int Top)[] Pillars,
	(int X, int Y)[] Chests, (int X, int Y, int Rx, int Ry)[] Banks, (int X, int Y, int R)[] Islets);

internal static class IriyTempleLayouts
{
	public static readonly TemplePlan[] All = [
		new("Broken moon",
			[new(26, 22, 21.5, 33, 22, 17.5, [(2.25, 2.42), (-1.05, -0.9), (0.55, 0.68)])],
			[new(31, 12, 50, false, 0.22, true), new(21, 20, 47, true, 0.35, false), new(12, 24, 38, true, 0.3, false)],
			[(23, 31, 8), (29, 31, 12), (42, 31, 6), (31, 21, 4), (40, 21, 7)],
			[(19, 29), (37, 19), (29, 10)],
			[(6, 22, 5, 2), (50, 20, 5, 2), (14, 3, 6, 2), (40, 3, 5, 2), (30, 40, 8, 2), (51, 27, 4, 2), (3, 31, 3, 1), (22, 27, 4, 1), (45, 27, 5, 1), (35, 9, 4, 1), (11, 14, 3, 1)],
			[(4, 5, 3), (50, 8, 2), (52, 33, 3), (6, 40, 2), (27, 1, 2), (46, 41, 2)]),
		new("Ring",
			[new(28, 22, 21.5, 28, 22, 15.5, [(0.3, 0.5), (1.5, 1.72), (2.6, 2.85), (-1.8, -1.55), (-0.75, -0.55)])],
			[new(25, 19, 37, false, 0.12, true), new(16, 22, 34, true, 0.35, false)],
			[(21, 25, 5), (35, 25, 6), (26, 16, 3)],
			[(9, 19), (27, 23), (45, 19)],
			[(28, 2, 6, 2), (28, 41, 7, 2), (5, 8, 3, 1), (51, 8, 3, 1), (5, 36, 3, 1), (51, 36, 3, 1), (28, 31, 5, 2), (14, 22, 2, 1)],
			[(10, 3, 2), (46, 3, 2), (3, 22, 2), (53, 22, 2)]),
		new("Bowl",
			[new(28, 21, 21.5, 28, 13, 17, [(1.0, 1.12), (2.1, 2.25)])],
			[new(27, 18, 38, true, 0.15, true), new(20, 13, 43, true, 0.3, false), new(12, 22, 34, true, 0.3, false)],
			[(24, 27, 5), (31, 27, 6), (16, 20, 4), (40, 20, 5), (28, 20, 6)],
			[(20, 25), (27, 18), (36, 25)],
			[(6, 10, 4, 2), (50, 10, 4, 2), (20, 4, 5, 1), (38, 3, 5, 1), (6, 36, 4, 2), (50, 36, 4, 2), (28, 8, 4, 1), (14, 31, 3, 1)],
			[(5, 18, 2), (51, 18, 2), (10, 4, 2), (46, 5, 2)]),
		new("Twin moons",
			[new(17, 22, 16.5, 23, 22, 13, [(2.4, 2.55), (-1.1, -0.95)]), new(39, 22, 15.5, 33, 22, 12, [(0.5, 0.65), (-2.2, -2.05)])],
			[new(31, 10, 46, false, 0.2, true), new(21, 16, 40, true, 0.3, false), new(13, 20, 36, true, 0.3, false)],
			[(20, 31, 7), (34, 31, 9), (26, 21, 4), (30, 21, 6)],
			[(13, 29), (27, 19), (41, 29)],
			[(28, 3, 8, 2), (28, 40, 8, 2), (5, 8, 3, 1), (51, 8, 3, 1), (5, 38, 3, 1), (51, 38, 3, 1), (28, 26, 3, 1)],
			[(27, 1, 2), (6, 4, 2), (50, 4, 2)]),
	];
}

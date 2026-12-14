using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// A sun temple under a glass dome, ringed by the broken hoops of an orrery.
internal static class Observatory
{
	public static IslandPlan Build(Random r) {
		var p = new IslandPlan(108, 70, r) { Anchor = (54, 42) };
		int cx = 54, ground = 42, half = r.Next(29, 34);
		p.Body(cx, ground, half, 11, Block.Dirt);
		p.Rect(cx - half + 6, ground - 1, cx + half - 6, ground, Block.Sunplate);
		p.Rect(cx - 19, ground - 3, cx + 19, ground - 2, Block.Sunplate);
		p.Rect(cx - 19, ground - 3, cx + 19, ground - 3, Block.Gold);
		int floor = ground - 3;

		// Hall: two thick jambs with a doorway each, under a gold cornice.
		p.Wall(cx - 9, floor - 12, cx + 9, floor - 1, Backing.Marble);
		p.Rect(cx - 10, floor - 12, cx - 9, floor - 1, Block.Sunplate);
		p.Rect(cx + 9, floor - 12, cx + 10, floor - 1, Block.Sunplate);
		p.Clear(cx - 10, floor - 4, cx - 9, floor - 1);
		p.Clear(cx + 9, floor - 4, cx + 10, floor - 1);
		p.Rect(cx - 12, floor - 14, cx + 12, floor - 13, Block.Gold);

		// Glass dome with the sun instrument inside.
		int eaves = floor - 14;
		for (int dx = -11; dx <= 11; dx++)
			for (int dy = -12; dy <= 0; dy++) {
				double d = Math.Sqrt(dx * dx + dy * dy);
				if (d >= 9.6 && d <= 11.2) p.Put(cx + dx, eaves + dy - 1, Block.Glass);
				else if (d < 9.6) p.Wall(cx + dx, eaves + dy - 1, cx + dx, eaves + dy - 1, Backing.Glass);
			}
		p.Rect(cx, eaves - 4, cx, eaves - 1, Block.Gold);
		p.Puff(cx, eaves - 6, 3, 2, Block.Gold);
		p.Rect(cx, eaves - 14, cx, eaves - 13, Block.Gold);
		p.Put(cx, eaves - 15, Block.Crystal);

		// Broken hoops.
		double cut = r.NextDouble() * 0.5 - 0.25;
		for (int x = 0; x < p.Width; x++)
			for (int y = 0; y < ground - 6; y++) {
				double dy = (y - (floor - 14)) * 1.55, a = Math.Atan2(dy, x - cx), d = Math.Sqrt((x - cx) * (x - cx) + dy * dy);
				if (d >= 24 && d <= 25.6 && !(a > cut - 0.45 && a < cut + 0.3) && !(a > 2.0 && a < 2.55)) p.Put(x, y, Block.Gold);
			}

		foreach (int side in new[] { -1, 1 }) {
			foreach (int offset in new[] { 15, 20 }) {
				int x = cx + side * offset, base_ = offset > 19 ? ground - 1 : floor, top = base_ - (offset == 15 ? 9 : 6);
				p.Rect(x, top, x, base_ - 1, Block.Column);
				p.Rect(x - 1, top - 1, x + 1, top - 1, Block.Sunplate);
				p.Clear(x - side, top, x - side, top + 1);
				p.Add(Furnishing.Lantern, x - side, top, 14);
			}
			// Orbiting islets, each carrying a golden orb.
			int ix = cx + side * r.Next(40, 46), iy = r.Next(18, 34);
			p.Body(ix, iy, r.Next(4, 7), 3);
			p.Rect(ix - 2, iy - 1, ix + 2, iy - 1, Block.Sunplate);
			p.Puff(ix, iy - 6, 2, 2, Block.Gold);
			p.Add(Furnishing.Lamp, ix - 3, iy - 3, 11);
			p.Body(cx + side * r.Next(34, 40), ground + r.Next(10, 14), 4, 3);
		}

		p.Add(Furnishing.Chest, cx - 1, floor - 2);
		p.Add(Furnishing.Chandelier, cx - 1, floor - 12, 15);
		foreach (int side in new[] { -1, 1 }) {
			p.Add(Furnishing.Banner, cx + side * 6, floor - 12, 8);
			p.Add(Furnishing.Statue, cx + side * 5 - 1, floor - 3, 1);
			p.Add(Furnishing.Lamp, cx + side * 3, floor - 3, 11);
			p.Add(Furnishing.Clock, cx + side * 13 - 1, floor - 5, 23);
		}
		p.Cloudlets(r.Next(9, 13));
		if (r.Next(2) == 0) p.Mirror();
		return p;
	}
}

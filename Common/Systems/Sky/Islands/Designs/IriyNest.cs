using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// The nest of the birds of Iriy: a woven bowl with eggs under a great twisted tree.
internal static class IriyNest
{
	public static IslandPlan Build(Random r) {
		var p = new IslandPlan(108, 76, r) { Anchor = (54, 46) };
		int cx = 54, rim = 40;
		p.Body(cx, rim + 11, r.Next(29, 34), 9);

		// Trunk and boughs.
		double sway = r.NextDouble() * 6;
		for (int y = 14; y < rim + 6; y++) {
			int x = cx + (int)(5 * Math.Sin(y * 0.22 + sway));
			p.Rect(x - 2, y, x + 2, y, Block.Wood);
		}
		foreach ((int x0, int y0, int x1, int y1) in new[] { (cx, 24, cx - 22, 17), (cx + 2, 21, cx + 24, 14), (cx, 32, cx - 27, 27) }) {
			for (int t = 0; t <= 45; t++) {
				double k = t / 45.0;
				int x = (int)Math.Round(x0 + (x1 - x0) * k), y = (int)Math.Round(y0 + (y1 - y0) * k + 3 * Math.Sin(k * Math.PI));
				p.Rect(x, y, x + 1, y + 1, Block.Wood);
			}
		}
		foreach ((int x, int y, int rx, int ry) in new[] { (cx - 22, 13, 13, 6), (cx + 24, 10, 14, 6), (cx, 9, 15, 7), (cx - 29, 25, 9, 4) }) {
			int jx = x + r.Next(-2, 3), jy = y + r.Next(-1, 2);
			p.Wall(jx - rx + 3, jy - 2, jx + rx - 3, jy + 3, Backing.Leaf);
			p.Puff(jx, jy, rx, ry, Block.Leaf);
		}

		// The bowl: woven wood and hay, open inside.
		for (int dx = -29; dx <= 29; dx++) {
			double k = dx / 29.0;
			int top = rim + (int)(3 * k * k) - (dx % 3 == 0 ? 1 : 0);
			int floor = rim + 11 - (int)(11 * k * k * k * k), inner = rim + 8 - (int)(9 * k * k);
			for (int y = top; y <= floor; y++) {
				if (y > inner || Math.Abs(dx) > 23) p.Put(cx + dx, y, (cx + dx + y * 2) % 7 < 2 ? Block.Hay : Block.Wood);
				else {
					p.Put(cx + dx, y, Block.None);
					p.Wall(cx + dx, y, cx + dx, y, Backing.Wood);
				}
			}
		}
		p.Rect(cx - 9, rim + 8, cx + 9, rim + 8, Block.Hay);
		foreach (int side in new[] { -1, 1 }) {
			// Loose twigs jutting from the rim.
			p.Rect(cx + side * 30 - 1, rim - 1, cx + side * 30 + 1, rim, Block.Wood);
			p.Rect(cx + side * 33, rim - 2, cx + side * 33, rim - 2, Block.Wood);
		}
		foreach ((int dx, int ry) in new[] { (-13, 4), (12, 3), (19, 2) }) {
			int ex = cx + dx + r.Next(-1, 2), ey = rim + 7 - ry;
			for (int dy = -ry; dy <= ry; dy++) {
				int half = (int)Math.Round(3 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(dy / (ry + 0.5), 2))) * (dy < 0 ? 0.82 : 1));
				p.Rect(ex - half, ey + dy, ex + half, ey + dy, Block.Snow);
			}
			p.Put(ex - 1, ey - 1, Block.Marble);
		}

		p.Add(Furnishing.Chest, cx - 1, rim + 6);
		foreach (int x in new[] { cx - 6, cx + 4 }) p.Add(Furnishing.Candle, x, rim + 7, 12);
		foreach (int dx in new[] { -30, -20, 18, 30 })
			for (int y = 14; y < 34; y++)
				if (p.Fits(new(Furnishing.Lantern, cx + dx, y, 37))) {
					p.Add(Furnishing.Lantern, cx + dx, y, 37);
					break;
				}
		foreach (int side in new[] { -1, 1 }) {
			int ix = cx + side * r.Next(40, 47), iy = r.Next(32, 46);
			p.Body(ix, iy, r.Next(5, 7), 4, Block.Dirt);
			p.Rect(ix - 3, iy, ix + 3, iy, Block.Grass);
			p.Tree(ix, iy, r.Next(5, 7), 5);
		}
		p.Vines(0.35, 9);
		p.Plants(0.7);
		p.Cloudlets(r.Next(9, 13));
		if (r.Next(2) == 0) p.Mirror();
		return p;
	}
}

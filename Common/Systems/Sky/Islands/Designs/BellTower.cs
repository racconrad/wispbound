using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// A bell tower on its own cloud, joined by plank bridges to two pavilions.
internal static class BellTower
{
	public static IslandPlan Build(Random r) {
		var p = new IslandPlan(108, 72, r) { Anchor = (54, 48) };
		int cx = 54, ground = 48;
		p.Body(cx, ground, r.Next(17, 21), 10, Block.Stone);
		p.Rect(cx - 13, ground - 1, cx + 13, ground - 1, Block.Marble);
		p.Rect(cx - 10, ground - 2, cx + 10, ground - 2, Block.Marble);
		int floor = ground - 2;

		p.Wall(cx - 6, floor - 22, cx + 6, floor - 1, Backing.Marble);
		p.Rect(cx - 8, floor - 22, cx - 7, floor - 1, Block.Marble);
		p.Rect(cx + 7, floor - 22, cx + 8, floor - 1, Block.Marble);
		p.Clear(cx - 8, floor - 4, cx - 7, floor - 1);
		p.Clear(cx + 7, floor - 4, cx + 8, floor - 1);
		foreach (int y in new[] { floor - 8, floor - 15 }) p.Rect(cx - 6, y, cx + 6, y, Block.Platform);

		// Belfry: the bell hangs in an open arch under a pointed roof.
		p.Rect(cx - 10, floor - 23, cx + 10, floor - 22, Block.Marble);
		foreach (int side in new[] { -1, 1 }) p.Rect(cx + side * 8 - (side > 0 ? 1 : 0), floor - 31, cx + side * 8 + (side < 0 ? 1 : 0), floor - 24, Block.Marble);
		p.Rect(cx, floor - 31, cx, floor - 30, Block.Column);
		p.Rect(cx - 1, floor - 29, cx + 1, floor - 29, Block.Gold);
		p.Rect(cx - 2, floor - 28, cx + 2, floor - 26, Block.Gold);
		p.Rect(cx - 3, floor - 25, cx + 3, floor - 25, Block.Gold);
		p.Roof(cx, floor - 32, 12);

		foreach (int side in new[] { -1, 1 }) {
			int ix = cx + side * r.Next(36, 40), iy = side < 0 ? r.Next(36, 42) : r.Next(27, 34);
			p.Body(ix, iy + 1, 11, 6);
			p.Rect(ix - 6, iy, ix + 6, iy, Block.Marble);
			foreach (int post in new[] { -5, 5 }) p.Rect(ix + post, iy - 7, ix + post, iy - 1, Block.Column);
			p.Rect(ix - 6, iy - 8, ix + 6, iy - 8, Block.Marble);
			p.Roof(ix, iy - 9, 8);
			p.Add(Furnishing.Lantern, ix, iy - 7, 14);
			p.Add(Furnishing.Statue, ix - 1, iy - 3, 13);

			// Sagging bridge from the pavilion to the tower's cloud.
			int x0 = ix - side * 7, x1 = cx + side * 14, y1 = ground - 1;
			for (int t = 0; t <= 60; t++) {
				double k = t / 60.0;
				int x = (int)Math.Round(x0 + (x1 - x0) * k), y = (int)Math.Round(iy + (y1 - iy) * k + 2 * Math.Sin(k * Math.PI));
				if (p.At(x, y) == Block.None) p.Put(x, y, Block.Platform);
			}
		}

		p.Add(Furnishing.Chest, cx - 1, floor - 2);
		p.Add(Furnishing.Clock, cx - 5, floor - 5, 23);
		p.Add(Furnishing.Bookcase, cx + 2, floor - 4, 20);
		p.Add(Furnishing.Table, cx - 1, floor - 10, 18);
		p.Add(Furnishing.Candle, cx, floor - 11, 12);
		p.Add(Furnishing.Chair, cx - 3, floor - 10, 19);
		p.Add(Furnishing.Lamp, cx + 4, floor - 11, 11);
		p.Add(Furnishing.Bookcase, cx - 5, floor - 19, 15);
		p.Add(Furnishing.Statue, cx + 2, floor - 18, 1);
		p.Add(Furnishing.Chandelier, cx - 1, floor - 21, 24);
		foreach (int side in new[] { -1, 1 }) {
			p.Add(Furnishing.Lantern, cx + side * 6, floor - 21, 14);
			p.Add(Furnishing.Banner, cx + side * 10, floor - 21, 2);
			p.Add(Furnishing.Lamp, cx + side * 12, ground - 4, 4);
		}
		p.Cloudlets(r.Next(10, 14));
		if (r.Next(2) == 0) p.Mirror();
		return p;
	}
}

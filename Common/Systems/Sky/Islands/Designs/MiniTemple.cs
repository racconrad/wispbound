using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// The small islands that fill the other places: each keeps the chest the game would have left there.
internal static class MiniTemple
{
	public const int Variants = 3;

	public static IslandPlan Build(Random r, int variant) {
		var p = new IslandPlan(60, 46, r) { Anchor = (30, 25) };
		int cx = 30, ground = 26;
		p.Body(cx, ground, r.Next(15, 19), 8, variant == 2 ? Block.Dirt : Block.None);
		switch (variant % Variants) {
			case 0: Shrine(p, cx, ground); break;
			case 1: SunAltar(p, cx, ground); break;
			default: Gazebo(p, cx, ground); break;
		}
		foreach (int side in new[] { -1, 1 })
			p.Body(cx + side * r.Next(23, 26), r.Next(14, 30), 3, 2);
		p.Cloudlets(r.Next(3, 6));
		if (r.Next(2) == 0) p.Mirror();
		return p;
	}

	// A roofed colonnade.
	private static void Shrine(IslandPlan p, int cx, int ground) {
		p.Rect(cx - 11, ground - 1, cx + 11, ground - 1, Block.Marble);
		int floor = ground - 1;
		p.Wall(cx - 7, floor - 9, cx + 7, floor - 1, Backing.Marble);
		foreach (int x in new[] { -9, -6, 6, 9 }) p.Rect(cx + x, floor - 9, cx + x, floor - 1, Block.Column);
		p.Rect(cx - 10, floor - 10, cx + 10, floor - 10, Block.Marble);
		p.Roof(cx, floor - 11, 12);
		p.Add(Furnishing.Chest, cx - 1, floor - 2);
		p.Add(Furnishing.Chandelier, cx - 1, floor - 9, 20);
		foreach (int side in new[] { -1, 1 }) {
			p.Add(Furnishing.Statue, cx + side * 4 - 1, floor - 3, 1);
			p.Add(Furnishing.Banner, cx + side * 7, floor - 9, 5);
			p.Add(Furnishing.Lamp, cx + side * 10, floor - 3, 11);
		}
	}

	// Steps up to the chest inside an open golden ring.
	private static void SunAltar(IslandPlan p, int cx, int ground) {
		for (int step = 0; step < 3; step++) p.Rect(cx - 10 + step * 3, ground - 1 - step, cx + 10 - step * 3, ground - 1 - step, Block.Sunplate);
		for (int x = cx - 13; x <= cx + 13; x++)
			for (int y = ground - 22; y < ground - 2; y++) {
				double d = Math.Sqrt(Math.Pow(x - cx, 2) + Math.Pow(y - (ground - 10), 2));
				if (d >= 9.6 && d <= 11 && y < ground - 4) p.Put(x, y, Block.Gold);
			}
		p.Add(Furnishing.Chest, cx - 1, ground - 5);
		foreach (int side in new[] { -1, 1 }) {
			p.Add(Furnishing.Lamp, cx + side * 6, ground - 5, 11);
			p.Add(Furnishing.Lantern, cx + side * 5, ground - 18, 14);
			p.Rect(cx + side * 13, ground - 6, cx + side * 13, ground - 1, Block.Column);
			p.Rect(cx + side * 13 - 1, ground - 7, cx + side * 13 + 1, ground - 7, Block.Sunplate);
		}
	}

	// A glass-domed garden pavilion.
	private static void Gazebo(IslandPlan p, int cx, int ground) {
		p.Rect(cx - 13, ground, cx + 13, ground, Block.Grass);
		p.Rect(cx - 8, ground - 1, cx + 8, ground - 1, Block.Slab);
		int floor = ground - 1;
		foreach (int side in new[] { -1, 1 }) {
			p.Rect(cx + side * 7, floor - 7, cx + side * 7, floor - 1, Block.Column);
			p.Tree(cx + side * 13, ground, 6, 5);
		}
		p.Rect(cx - 8, floor - 8, cx + 8, floor - 8, Block.Marble);
		foreach (int side in new[] { -1, 1 }) p.Add(Furnishing.Lantern, cx + side * 6, floor - 7, 30);
		for (int dx = -8; dx <= 8; dx++)
			for (int dy = -8; dy <= 0; dy++) {
				double d = Math.Sqrt(dx * dx + dy * dy);
				if (d >= 6.8 && d <= 8.2) p.Put(cx + dx, floor - 9 + dy, Block.Glass);
				else if (d < 6.8) p.Wall(cx + dx, floor - 9 + dy, cx + dx, floor - 9 + dy, Backing.Glass);
			}
		p.Rect(cx, floor - 19, cx, floor - 18, Block.Crystal);
		p.Add(Furnishing.Chest, cx - 1, floor - 2);
		p.Add(Furnishing.Table, cx + 2, floor - 2, 15);
		p.Add(Furnishing.Candle, cx + 3, floor - 3, 16);
		p.Add(Furnishing.Chair, cx - 4, floor - 2, 19);
		p.Vines(0.35, 6);
		p.Plants(0.7);
	}
}

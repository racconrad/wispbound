using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// A still pond under a marble crescent, with trees, crystals and stepping stones.
internal static class MoonGarden
{
	public static IslandPlan Build(Random r) {
		var p = new IslandPlan(108, 64, r) { Anchor = (54, 36) };
		int cx = 54, ground = 36, half = r.Next(36, 40), pond = r.Next(18, 22);
		p.Body(cx, ground, half, 17, Block.Dirt);
		p.Rect(cx - half + 3, ground, cx + half - 3, ground, Block.Grass);
		for (int dx = -pond; dx <= pond; dx++) {
			int depth = 1 + (int)(6 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(dx / (double)pond, 2))));
			for (int dy = 0; dy < depth; dy++) p.Pool(cx + dx, ground + dy);
			p.Put(cx + dx, ground + depth, Block.Slab);
		}
		for (int side = -1; side <= 1; side += 2)
			for (int dy = 0; dy < 3; dy++) p.Put(cx + side * (pond + 1), ground + dy, Block.Slab);

		// Stepping stones across the water.
		for (int x = cx - pond + 5; x < cx + pond - 6; x += 9)
			p.Rect(x, ground - 1 - r.Next(2), x + 2, ground - 1, Block.Slab);

		// The crescent.
		for (int x = cx - 20; x <= cx + 20; x++)
			for (int y = 4; y < ground - 3; y++) {
				bool outer = Math.Pow(x - cx, 2) + Math.Pow(y - 22, 2) <= 18 * 18;
				bool inner = Math.Pow(x - cx - 8, 2) + Math.Pow(y - 18, 2) <= 16 * 16;
				if (outer && !inner) p.Put(x, y, Block.Marble);
			}

		foreach (int side in new[] { -1, 1 }) {
			int tx = cx + side * (pond + r.Next(9, 12));
			p.Tree(tx, ground, r.Next(8, 11), r.Next(7, 9));
			for (int i = 0; i < 3; i++) {
				int x = cx + side * (half - 4 - i * 2), height = r.Next(2, 8 - i);
				p.Rect(x, ground - height, x, ground - 1, Block.Crystal);
			}
			// Moon gate at the water's edge.
			int gate = cx + side * (pond + 4);
			p.Clear(gate - 1, ground - 6, gate + 1, ground - 1);
			p.Rect(gate, ground - 6, gate, ground - 1, Block.Column);
			p.Rect(gate - 1, ground - 7, gate + 1, ground - 7, Block.Marble);
			p.Add(Furnishing.Lantern, gate - side, ground - 6, 30);
			p.Add(Furnishing.Statue, cx + side * (pond + 1) + (side < 0 ? -2 : 1), ground - 3, 14);
			int ix = cx + side * r.Next(42, 48), iy = r.Next(14, 28);
			p.Body(ix, iy, r.Next(4, 6), 3);
			p.Rect(ix, iy - 4, ix, iy - 1, Block.Crystal);
			p.Add(Furnishing.Lamp, ix - side * 2, iy - 3, 29);
		}

		int bank = r.Next(2) == 0 ? -1 : 1, chest = cx + bank * (pond + 6);
		p.Clear(chest, ground - 2, chest + 1, ground - 1);
		p.Add(Furnishing.Chest, chest, ground - 2);
		p.Vines(0.3, 8);
		p.Plants(0.6);
		p.Cloudlets(r.Next(9, 13));
		return p;
	}
}

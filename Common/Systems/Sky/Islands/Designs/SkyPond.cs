using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// What takes the place of a sky lake: water in a cloud bowl with a tree and a broken arch. No chest, as before.
internal static class SkyPond
{
	public static IslandPlan Build(Random r) {
		var p = new IslandPlan(60, 46, r) { Anchor = (30, 22) };
		int cx = 30, ground = 22, half = r.Next(19, 23), pond = half - 8;
		p.Body(cx, ground, half, 11);
		for (int dx = -pond; dx <= pond; dx++) {
			int depth = 1 + (int)(5 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(dx / (double)pond, 2))));
			for (int dy = 0; dy < depth; dy++) p.Pool(cx + dx, ground + dy);
			p.Put(cx + dx, ground + depth, Block.Cloud);
		}
		for (int side = -1; side <= 1; side += 2)
			for (int dy = 0; dy < 3; dy++) p.Put(cx + side * (pond + 1), ground + dy, Block.Cloud);
		int bank = cx - half + 4;
		p.Rect(bank - 3, ground, bank + 3, ground, Block.Grass);
		p.Tree(bank, ground, r.Next(6, 9), 6);
		int arch = cx + half - 4;
		p.Rect(arch - 3, ground, arch + 3, ground, Block.Marble);
		p.Rect(arch - 2, ground - 7, arch - 2, ground - 1, Block.Column);
		p.Rect(arch + 2, ground - 4, arch + 2, ground - 1, Block.Column);
		p.Rect(arch - 3, ground - 8, arch, ground - 8, Block.Marble);
		p.Add(Furnishing.Lantern, arch - 1, ground - 7, 30);
		p.Vines(0.4, 7);
		p.Plants(0.8);
		p.Cloudlets(r.Next(4, 7));
		if (r.Next(2) == 0) p.Mirror();
		return p;
	}
}

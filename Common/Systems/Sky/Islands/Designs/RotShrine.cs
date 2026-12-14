using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// The world's missing evil, alone in the sky. Each evil has its own shrine on an island of the same make.
internal static partial class RotShrine
{
	// Chest tile styles: the locked biome chests and their wooden kin.
	public const int LockedCorruption = 24, LockedCrimson = 25;
	private const int Ebonwood = 7, Shadewood = 14;
	private const int Cx = 55, Ground = 44;

	public static IslandPlan Build(Random r, bool crimson) {
		var p = new IslandPlan(110, 76, r) { Anchor = (Cx, 38) };
		int reach = r.Next(34, 38);
		Island(p, Cx, Ground, reach, 18);
		foreach (int side in new[] { -1, 1 }) Island(p, Cx + side * r.Next(43, 47), r.Next(28, 54), 5, 5);
		if (crimson) Maw(p, reach);
		else Sanctum(p);
		Brambles(p);
		p.Cloudlets(r.Next(2, 5));
		if (r.Next(2) == 0) p.Mirror();
		return p;
	}

	// Earth under a grassed top, held in a rind of evil stone that ends in ragged points.
	private static void Island(IslandPlan p, int cx, int top, int rx, int depth) {
		double wobble = 0;
		for (int x = cx - rx; x <= cx + rx; x++) {
			double k = 1 - Math.Pow((x - cx) / (double)rx, 2);
			wobble = Math.Clamp(wobble + p.Random.NextDouble() * 2 - 1, -2, 2);
			int d = Math.Max(1, (int)(depth * Math.Sqrt(Math.Max(k, 0)) + wobble));
			p.Put(x, top, Block.EvilGrass);
			for (int dy = 1; dy <= d; dy++) {
				bool rind = dy > d * 0.55 || Math.Abs(x - cx) > rx - 3 || p.Random.Next(14) == 0;
				p.Put(x, top + dy, rind ? Block.EvilStone : Block.Dirt);
			}
			if (k > 0.1 && p.Random.Next(6) == 0)
				for (int dy = 1, length = p.Random.Next(2, 6); dy <= length; dy++) p.Put(x, top + d + dy, Block.EvilStone);
		}
	}

	// A line of blocks, thickened sideways.
	private static void Stroke(IslandPlan p, int x0, int y0, int x1, int y1, Block block, int thick = 1) {
		int steps = Math.Max(1, Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)));
		for (int i = 0, last = y0; i <= steps; i++) {
			int x = x0 + (int)Math.Round((x1 - x0) * i / (double)steps), y = y0 + (int)Math.Round((y1 - y0) * i / (double)steps);
			// A corner block on each diagonal step: blocks touching only by a corner read as loose beads.
			if (y != last) p.Rect(x, last, x + thick - 1, last, block);
			p.Rect(x, y, x + thick - 1, y, block);
			last = y;
		}
	}

	// A basin cut into the island: the biome's own water reads as blood or as rot.
	private static void Basin(IslandPlan p, int left, int width, int deep, Block lining) {
		p.Rect(left - 1, Ground, left + width, Ground + deep, lining);
		for (int x = left; x < left + width; x++)
			for (int y = Ground; y < Ground + deep; y++) p.Pool(x, y);
	}

	// Stepped altar with the biome chest on top and its lights around it.
	private static void Altar(IslandPlan p, Block stone, int lamp) {
		for (int step = 0; step < 3; step++) p.Rect(Cx - 9 + step * 2, Ground - 1 - step, Cx + 9 - step * 2, Ground - 1 - step, stone);
		foreach (int side in new[] { -1, 1 }) p.Add(Furnishing.Lamp, Cx + side * 4, Ground - 6, lamp);
	}

	private static void Brambles(IslandPlan p) {
		for (int x = 2; x < p.Width - 2; x++)
			for (int y = 4; y < p.Height - 1; y++) {
				if (p.Blocks[x, y] != Block.EvilGrass || p.Random.Next(5) != 0) continue;
				for (int k = 1, height = p.Random.Next(1, 4); k <= height; k++) {
					if (p.At(x, y - k) != Block.None || p.Water[x, y - k] || p.Occupied(x, y - k)) break;
					p.Put(x, y - k, Block.Thorn);
				}
			}
	}
}

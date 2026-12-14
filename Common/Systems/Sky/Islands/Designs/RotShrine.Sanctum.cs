using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// Corruption: a ruined sanctum rotting under a broken arch, between dead trees and stagnant pools.
internal static partial class RotShrine
{
	private static void Sanctum(IslandPlan p) {
		Burrow(p);
		for (int x = Cx - 9; x <= Cx + 9; x++)
			for (int y = Ground - 19; y < Ground; y++)
				if (Math.Abs(x - Cx) <= 9 - Math.Max(0, Ground - 12 - y)) p.Wall(x, y, x, y, Backing.EvilBrick);
		for (int hole = 0; hole < 5; hole++) {
			int hx = Cx + p.Random.Next(-8, 8), hy = Ground - p.Random.Next(3, 17);
			p.Wall(hx, hy, hx + p.Random.Next(1, 3), hy + p.Random.Next(1, 3), Backing.None);
		}
		Arch(p);
		foreach (int side in new[] { -1, 1 }) {
			Basin(p, Cx + side * 23 - 2, 5, 2, Block.Lesion);
			foreach (int x in new[] { 14, 19 }) Ruin(p, Cx + side * x, x == 14 ? p.Random.Next(6, 11) : p.Random.Next(2, 6));
			DeadTree(p, Cx + side * p.Random.Next(29, 32), side);
		}
		Altar(p, Block.Lesion, 33);
		p.Add(Furnishing.Chest, Cx - 1, Ground - 5, LockedCorruption);
		p.Add(Furnishing.Chandelier, Cx - 1, Ground - 20, 39);
		p.Add(Furnishing.Chest, Cx + 16, Ground - 2, Ebonwood);
		// Pustules bursting from the soil.
		foreach (int x in new[] { -26, -17, 27 }) p.Rect(Cx + x, Ground - p.Random.Next(1, 3), Cx + x + 1, Ground - 1, Block.Lesion);
	}

	private static void Arch(IslandPlan p) {
		int broken = p.Random.Next(2) * 2 - 1;
		foreach (int side in new[] { -1, 1 }) {
			p.Rect(Cx + side * 10 - 1, Ground - 12, Cx + side * 10, Ground - 1, Block.EvilBrick);
			int px = Cx + side * 10, py = Ground - 12;
			for (int up = 1; up <= 10; up++) {
				int x = Cx + side * (int)Math.Round(10 * (1 - up * up / 110.0));
				if (side != broken || up is < 5 or > 6) Stroke(p, px, py, x, Ground - 12 - up, Block.EvilBrick, 2);
				(px, py) = (x, Ground - 12 - up);
			}
		}
		p.Rect(Cx - 3, Ground - 22, Cx + 3, Ground - 21, Block.EvilBrick);
		p.Rect(Cx, Ground - 27, Cx, Ground - 23, Block.EvilBrick);
	}

	private static void Ruin(IslandPlan p, int x, int height) {
		p.Rect(x, Ground - height, x + 1, Ground - 1, Block.EvilBrick);
		p.Put(x + p.Random.Next(2), Ground - height - 1, Block.EvilBrick);
	}

	// A worm's tunnel winding through the earth, lined with stone as the game's chasms are.
	private static void Burrow(IslandPlan p) {
		double phase = p.Random.NextDouble() * 6;
		foreach (bool carve in new[] { false, true })
			for (int x = Cx - 25; x <= Cx + 25; x++) {
				int cy = Ground + 10 + (int)Math.Round(2.6 * Math.Sin(x * 0.24 + phase));
				int reach = 1 + (int)Math.Round(1 + Math.Sin(x * 0.53 + phase)) + (carve ? 0 : 3);
				for (int y = cy - reach; y <= cy + reach; y++) {
					if (!carve) {
						if (p.At(x, y) == Block.Dirt) p.Put(x, y, Block.EvilStone);
					} else if (p.At(x, y) != Block.None) {
						p.Clear(x, y, x, y);
						p.Wall(x, y, x, y, Backing.Cavern);
					}
				}
			}
	}

	// A crooked leafless trunk whose bare limbs carry webs.
	private static void DeadTree(IslandPlan p, int x, int side) {
		int height = p.Random.Next(16, 20), at = x;
		for (int up = 0; up < height; up++) {
			if (up % 5 == 4) at += p.Random.Next(-1, 2);
			p.Rect(at, Ground - 1 - up, at + (up < height / 2 ? 1 : 0), Ground - 1 - up, Block.DeadWood);
		}
		p.Rect(x - 2, Ground - 1, x + 3, Ground - 1, Block.DeadWood);
		int crown = Ground - height;
		Limb(p, at, crown, -side, 6, 6);
		Limb(p, at, crown + 3, side, 5, 4);
		int low = Ground - 10;
		Limb(p, x, low, -side, p.Random.Next(6, 8), 2);
		p.Add(Furnishing.Lantern, x - side * 3, low, 39);
		p.Cobwebs(x - side * 4, crown - 2, 3);
		p.Cobwebs(x + side * 4, crown + 1, 2);
	}

	private static void Limb(IslandPlan p, int x, int y, int way, int length, int rise) {
		Stroke(p, x, y, x + way * length / 2, y - 1, Block.DeadWood);
		Stroke(p, x + way * length / 2, y - 1, x + way * length, y - rise, Block.DeadWood);
		Stroke(p, x + way * length / 2, y - 1, x + way * (length / 2 + 1), y - rise, Block.DeadWood);
	}
}

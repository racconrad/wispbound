using System;

namespace Wispbound.Common.Systems.Sky.Islands.Designs;

// Crimson: an altar inside an open maw, caged by ribs under a great skull, between pools of blood.
internal static partial class RotShrine
{
	private static void Maw(IslandPlan p, int reach) {
		// The membrane stretched behind everything.
		for (int x = Cx - 11; x <= Cx + 11; x++)
			for (int y = Ground - 20; y < Ground; y++) {
				double far = Math.Pow((x - Cx) / 11.0, 2) + Math.Pow((y - (Ground - 9)) / 12.0, 2);
				// Torn only at its rim.
				if (far <= 1 && (far < 0.7 || p.Random.Next(3) != 0)) p.Wall(x, y, x, y, Backing.Flesh);
			}
		foreach (int side in new[] { -1, 1 }) {
			Basin(p, Cx + side * 15 - 2, 5, 3, Block.Flesh);
			for (int rib = 0; rib < 2; rib++) Rib(p, side, Cx + side * (11 + rib * 8), 21 - rib * 5);
			Fang(p, Cx + side * (reach - 3), Ground - 1, p.Random.Next(18, 22), -side);
			// Teeth under the jaw.
			for (int x = 7; x < reach - 6; x += p.Random.Next(6, 9)) Tooth(p, Cx + side * x, p.Random.Next(6, 10));
		}
		Skull(p);
		Altar(p, Block.Flesh, 3);
		p.Add(Furnishing.Chest, Cx - 1, Ground - 5, LockedCrimson);
		p.Add(Furnishing.Chandelier, Cx - 1, Ground - 17, 9);
		p.Add(Furnishing.Chest, Cx + 22, Ground - 2, Shadewood);
		foreach (int side in new[] { -1, 1 }) {
			// Lanterns under the tips of the outer ribs.
			p.Add(Furnishing.Lantern, Cx + side * 13, Ground - 15, 12);
			// The skull's eyes burn.
			p.Add(Furnishing.Lantern, Cx + side * 3, Ground - 25, 12);
		}
	}

	private static void Rib(IslandPlan p, int side, int foot, int height) {
		int px = foot, py = Ground - 1;
		for (int up = 1; up <= height; up++) {
			double t = up / (double)height;
			int x = foot + side * (int)Math.Round(3 * Math.Sin(Math.PI * t) - 6 * t * t);
			Stroke(p, px, py, x, Ground - 1 - up, Block.Bone, t < 0.75 ? 2 : 1);
			(px, py) = (x, Ground - 1 - up);
		}
	}

	private static void Skull(IslandPlan p) {
		const int top = Ground - 23;
		for (int x = Cx - 8; x <= Cx + 8; x++)
			for (int y = top - 6; y <= top + 5; y++)
				if (Math.Pow((x - Cx) / 8.4, 2) + Math.Pow((y - top) / 6.4, 2) <= 1) p.Put(x, y, Block.Bone);
		foreach (int side in new[] { -1, 1 }) Socket(p, Cx + side * 3, top - 1, 1);
		Socket(p, Cx, top + 2, 0);
		p.Rect(Cx - 6, Ground - 18, Cx + 6, Ground - 18, Block.Bone);
		foreach (int x in new[] { -6, -4, -2, 2, 4, 6 }) p.Rect(Cx + x, Ground - 17, Cx + x, Ground - 17 + (Math.Abs(x) == 4 ? 1 : 0), Block.Bone);
	}

	private static void Socket(IslandPlan p, int cx, int cy, int half) {
		p.Clear(cx - half, cy - half, cx + half, cy + half);
		p.Wall(cx - half, cy - half, cx + half, cy + half, Backing.Cavern);
	}

	// A great curved tusk rising from the rim.
	private static void Fang(IslandPlan p, int x, int foot, int height, int lean) {
		for (int up = 0; up < height; up++) {
			int at = x + lean * up * up / (height * 2), thick = up < height / 2 ? 4 : up < height * 3 / 4 ? 3 : up < height - 2 ? 2 : 1;
			p.Rect(at - thick / 2, foot - up, at - thick / 2 + thick - 1, foot - up, Block.Bone);
		}
	}

	private static void Tooth(IslandPlan p, int x, int length) {
		int y = Ground + 4;
		while (p.At(x, y) != Block.None) y++;
		for (int i = -1; i < length && y + i < p.Height - 2; i++)
			p.Rect(x - (i < length / 3 ? 1 : 0), y + i, x + (i < length * 2 / 3 ? 1 : 0), y + i, Block.Bone);
	}
}

using System;

namespace Wispbound.Common.Systems.Sky.Islands;

internal sealed partial class IslandPlan
{
	/// <summary>Flat on top, round and ragged underneath, with a rain-cloud belly and wisps trailing below.</summary>
	public void Body(int cx, int top, int rx, int depth, Block core = Block.None) {
		double wobble = 0;
		for (int x = cx - rx; x <= cx + rx; x++) {
			double k = 1 - Math.Pow((x - cx) / (double)rx, 2);
			wobble = Math.Clamp(wobble + Random.NextDouble() * 2 - 1, -2, 2);
			int d = Math.Max(1, (int)(depth * Math.Sqrt(Math.Max(k, 0)) + wobble) + (k > 0.2 ? Random.Next(4) : 0));
			for (int dy = 0; dy <= d; dy++) {
				Block block = Block.Cloud;
				if (core != Block.None && dy >= 1 && dy < d * 0.55 && Math.Abs(x - cx) < rx - 3) block = core;
				else if (d > 4 && dy >= d - 1) block = Block.Rain;
				else if (dy > 1 && Random.Next(9) == 0) block = Block.Snow;
				Put(x, top + dy, block);
			}
			if (k > 0.1 && Random.Next(7) == 0)
				for (int dy = 1, length = Random.Next(2, 6); dy <= length; dy++) Put(x, top + d + dy, Block.Cloud);
		}
	}

	/// <summary>A loose tuft of cloud; it never replaces what is already there.</summary>
	public void Puff(int cx, int cy, int rx, int ry, Block block = Block.Cloud) {
		for (int dx = -rx; dx <= rx; dx++)
			for (int dy = -ry; dy <= ry; dy++)
				if (Math.Pow(dx / (double)rx, 2) + Math.Pow(dy / (double)ry, 2) <= 1.05 && Random.NextDouble() > 0.07
					&& At(cx + dx, cy + dy) == Block.None)
					Put(cx + dx, cy + dy, block);
	}

	/// <summary>Cloudlets drifting around the island: three lobes each, so none reads as a block.</summary>
	public void Cloudlets(int count) {
		for (int made = 0, attempt = 0; made < count && attempt < count * 30; attempt++) {
			int x = Random.Next(10, Width - 10), y = Random.Next(5, Height - 5);
			if (!Vacant(x - 9, y - 5, x + 9, y + 5)) continue;
			int size = Random.Next(2, 5);
			Puff(x, y, size + 2, 2);
			Puff(x - size, y + 1, size, 1);
			Puff(x + size, y, size, 2, Random.Next(4) == 0 ? Block.Snow : Block.Cloud);
			made++;
		}
	}

	private bool Vacant(int x0, int y0, int x1, int y1) {
		for (int x = x0; x <= x1; x++)
			for (int y = y0; y <= y1; y++)
				if (At(x, y) != Block.None || Inside(x, y) && (Walls[x, y] != Backing.None || Water[x, y]) || Occupied(x, y)) return false;
		return true;
	}

	/// <summary>Vines under grass and leaves only: anything else would drop them in game.</summary>
	public void Vines(double chance, int longest) {
		for (int x = 0; x < Width; x++)
			for (int y = 0; y < Height - 1; y++) {
				if (Blocks[x, y] is not (Block.Grass or Block.Leaf) || Blocks[x, y + 1] != Block.None || Random.NextDouble() >= chance) continue;
				for (int k = 1, length = Random.Next(2, longest); k <= length && At(x, y + k) == Block.None && !Water[x, Math.Min(y + k, Height - 1)] && !Occupied(x, y + k); k++)
					Put(x, y + k, Block.Vine);
			}
	}

	public void Plants(double chance, Block soil = Block.Grass, Block plant = Block.Plant) {
		for (int x = 0; x < Width; x++)
			for (int y = 1; y < Height; y++)
				if (Blocks[x, y] == soil && Blocks[x, y - 1] == Block.None && !Water[x, y - 1] && !Occupied(x, y - 1)
					&& Random.NextDouble() < chance)
					Blocks[x, y - 1] = plant;
	}

	/// <summary>A round leafy crown on a short trunk, rooted on the given ground row.</summary>
	public void Tree(int x, int ground, int height, int crown) {
		Puff(x, ground - height - 1, crown, crown * 2 / 3, Block.Leaf);
		for (int dx = -crown / 2; dx <= crown / 2; dx++)
			for (int dy = -1; dy <= 2; dy++)
				if (Inside(x + dx, ground - height + dy)) Walls[x + dx, ground - height + dy] = Backing.Leaf;
		Rect(x - 1, ground - height + 1, x, ground - 1, Block.Wood);
	}

	/// <summary>A torn web: it fills only what is empty.</summary>
	public void Cobwebs(int cx, int cy, int radius) {
		for (int x = cx - radius; x <= cx + radius; x++)
			for (int y = cy - radius; y <= cy + radius; y++)
				if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= radius * radius && At(x, y) == Block.None && !Occupied(x, y)
					&& Random.Next(3) != 0) Put(x, y, Block.Web);
	}

	/// <summary>A pointed roof whose base row is at <paramref name="y"/>.</summary>
	public void Roof(int cx, int y, int half, Block block = Block.Shingle) {
		for (int row = 0; half - row * 2 >= 0; row++) Rect(cx - (half - row * 2), y - row, cx + (half - row * 2), y - row, block);
		int tip = y - half / 2;
		Rect(cx, tip - 2, cx, tip - 1, Block.Gold);
	}
}

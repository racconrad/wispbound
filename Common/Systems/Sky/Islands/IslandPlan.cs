using System;
using System.Collections.Generic;

namespace Wispbound.Common.Systems.Sky.Islands;

// An island as plain cells, free of the game so the tests can build and draw it. The painter maps these to tiles.
internal enum Block : byte { None, Cloud, Rain, Snow, Sunplate, Gold, Marble, Dirt, Grass, Stone, Slab, Glass, Crystal, Wood, Leaf, Hay, Shingle, Platform, Column, Vine, Plant, EvilStone, EvilGrass, EvilBrick, EvilPlant, Bone, Flesh, Lesion, DeadWood, Web, Thorn }

internal enum Backing : byte { None, Disc, Glass, Cloud, Leaf, Marble, Wood, EvilBrick, Flesh, Cavern }

internal sealed partial class IslandPlan(int width, int height, Random random)
{
	public int Width { get; } = width;
	public int Height { get; } = height;
	public Random Random { get; } = random;
	/// <summary>The cell laid on the spot where the game would have put its island.</summary>
	public (int X, int Y) Anchor { get; set; } = (width / 2, height * 3 / 5);
	public Block[,] Blocks { get; } = new Block[width, height];
	public Backing[,] Walls { get; } = new Backing[width, height];
	public bool[,] Water { get; } = new bool[width, height];
	public List<Piece> Pieces { get; } = new();
	/// <summary>Pieces a design asked for that had no room; the tests keep this empty.</summary>
	public List<Piece> Rejected { get; } = new();

	public bool Inside(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

	public Block At(int x, int y) => Inside(x, y) ? Blocks[x, y] : Block.None;

	public void Put(int x, int y, Block block) {
		if (Inside(x, y)) Blocks[x, y] = block;
	}

	public void Clear(int x0, int y0, int x1, int y1) => Rect(x0, y0, x1, y1, Block.None);

	public void Rect(int x0, int y0, int x1, int y1, Block block) {
		for (int x = x0; x <= x1; x++)
			for (int y = y0; y <= y1; y++) Put(x, y, block);
	}

	public void Wall(int x0, int y0, int x1, int y1, Backing wall) {
		for (int x = x0; x <= x1; x++)
			for (int y = y0; y <= y1; y++)
				if (Inside(x, y)) Walls[x, y] = wall;
	}

	public void Pool(int x, int y) {
		if (!Inside(x, y)) return;
		Blocks[x, y] = Block.None;
		Water[x, y] = true;
	}

	/// <summary>Adds the piece only where all of it is free and it has something to stand on or hang from.</summary>
	public bool Add(Furnishing kind, int x, int y, int style = 0) {
		var piece = new Piece(kind, x, y, style);
		if (!Fits(piece)) {
			Rejected.Add(piece);
			return false;
		}
		Pieces.Add(piece);
		return true;
	}

	public bool Fits(Piece piece) {
		(int w, int h) = piece.Size;
		for (int x = piece.X; x < piece.X + w; x++)
			for (int y = piece.Y; y < piece.Y + h; y++)
				if (!Inside(x, y) || Blocks[x, y] != Block.None || Water[x, y] || Occupied(x, y)) return false;
		int anchor = piece.Hangs ? piece.Y - 1 : piece.Y + h;
		for (int x = piece.X; x < piece.X + w; x++)
			if (!Holds(At(x, anchor), piece.Hangs) && !(piece.Kind == Furnishing.Candle && OnTable(x, anchor))) return false;
		return true;
	}

	public bool Occupied(int x, int y) {
		foreach (Piece other in Pieces) {
			(int w, int h) = other.Size;
			if (x >= other.X && x < other.X + w && y >= other.Y && y < other.Y + h) return true;
		}
		return false;
	}

	private bool OnTable(int x, int y) => Pieces.Exists(p => p.Kind == Furnishing.Table && y == p.Y && x >= p.X && x < p.X + p.Size.W);

	private static bool Holds(Block block, bool hanging) => block switch {
		Block.None or Block.Column or Block.Vine or Block.Plant or Block.Web or Block.Thorn => false,
		Block.Platform => !hanging,
		_ => true,
	};

	public void Mirror() {
		for (int x = 0; x < Width / 2; x++)
			for (int y = 0; y < Height; y++) {
				int o = Width - 1 - x;
				(Blocks[x, y], Blocks[o, y]) = (Blocks[o, y], Blocks[x, y]);
				(Walls[x, y], Walls[o, y]) = (Walls[o, y], Walls[x, y]);
				(Water[x, y], Water[o, y]) = (Water[o, y], Water[x, y]);
			}
		for (int i = 0; i < Pieces.Count; i++)
			Pieces[i] = Pieces[i] with { X = Width - Pieces[i].X - Pieces[i].Size.W };
		Anchor = (Width - 1 - Anchor.X, Anchor.Y);
	}
}

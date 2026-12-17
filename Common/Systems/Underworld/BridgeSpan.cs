using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Systems.Underworld;

/// <summary>An open stretch of the underworld between two shores of equal height: where a bridge with a tower at each end fits.</summary>
internal sealed class BridgeSpan
{
	public const int Tower = 3, MinWidth = 20, MaxWidth = 70, MaxPillar = 35, Clearance = 8;

	// First and Last are the open columns between the shores; Row is the row of the shore ground, one under the walkway.
	public int First, Last, Row, Bottom;

	public int Width => Last - First + 1;

	public int Deck => Width - Tower * 2;

	public Rectangle Area => new(First - 1, Row - Clearance - 1, Width + 2, Bottom - Row + Clearance + 3);

	// A catenary: level with the towers at both ends, about a tenth of the deck lower in the middle.
	public int DeckRow(int i) {
		double t = (i + 0.5) / Deck, k = 2.0;
		double sag = Math.Max(2, Deck / 10) * (Math.Cosh(k) - Math.Cosh(k * (2 * t - 1))) / (Math.Cosh(k) - 1);
		return Row + (int)Math.Round(sag);
	}

	public static bool Solid(int i, int j) => WorldGen.InWorld(i, j, 5) && Main.tile[i, j].HasTile;

	public static BridgeSpan TryFind(int x, int row) {
		if (Solid(x, row) || Solid(x, row - 1)) return null;
		if (Shore(x, row, -1) is not int left || Shore(x, row, 1) is not int right) return null;
		BridgeSpan span = new() { First = left + 1, Last = right - 1, Row = row, Bottom = row };
		return span.Width is >= MinWidth and <= MaxWidth && span.Fits() ? span : null;
	}

	// The first column that has ground at deck level with free air over it; a wall in the way is no shore.
	private static int? Shore(int x, int row, int step) {
		for (int c = x, n = 0; n <= MaxWidth + 1; c += step, n++) {
			if (Solid(c, row - 1)) return null;
			if (Solid(c, row) && Solid(c + step, row)) return c;
		}
		return null;
	}

	private bool Fits() {
		for (int tower = 0; tower < Tower; tower++)
			foreach (int c in new[] { First + tower, Last - tower }) {
				for (int j = Row - Clearance; j < Row; j++)
					if (Solid(c, j)) return false;
				int bottom = Pillar(c);
				if (bottom < 0) return false;
				Bottom = Math.Max(Bottom, bottom);
			}
		int over = 0;
		for (int i = 0; i < Deck; i++) {
			int c = First + Tower + i, y = DeckRow(i);
			for (int j = y - 4; j <= y; j++)
				if (Solid(c, j)) return false;
			bool drop = true;
			for (int j = y + 1; j <= y + 6; j++) drop &= !Solid(c, j);
			if (drop) over++;
		}
		return over >= Deck * 0.6f;
	}

	// The last open row above solid ground, or -1 when nothing carries a tower there.
	public int Pillar(int c) {
		for (int j = Row; j < Row + MaxPillar; j++)
			if (Solid(c, j + 1)) return j;
		return -1;
	}
}

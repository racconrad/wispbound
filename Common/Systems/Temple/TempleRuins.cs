using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Stumps of columns, sagging roof blocks, painted pillars that no longer reach the ceiling, and moss.</summary>
internal static class TempleRuins
{
	public static void Break(int x, int y) {
		// Green and dark stains instead of other walls, so the temple stays the temple.
		if ((x / 7 * 31 + y / 5 * 17) % 7 == 0)
			WorldGen.paintWall(x, y, PaintID.GreenPaint);
		else if ((x / 5 * 13 + y / 4 * 29) % 13 == 0)
			WorldGen.paintWall(x, y, PaintID.BrownPaint);
		bool floor = TempleDecor.Brick(x, y + 1), roof = TempleDecor.Brick(x, y - 1);
		if (floor && WorldGen.genRand.NextBool(22))
			Stump(x, y);
		else if (floor && WorldGen.genRand.NextBool(18))
			Pillar(x, y);
		else if (roof && WorldGen.genRand.NextBool(14))
			Sag(x, y);
	}

	// A broken column, low enough to hop over.
	private static void Stump(int x, int y) {
		if (!TempleDecor.Brick(x + 1, y + 1) || !TempleDecor.Clear(x - 2, y - 4, 6, 5))
			return;
		int tall = WorldGen.genRand.Next(2);
		TempleBrush.Brick(x, y);
		TempleBrush.Brick(x + 1, y);
		int crown = y - tall;
		if (tall > 0)
			TempleBrush.Brick(WorldGen.genRand.NextBool() ? x : x + 1, crown);
		for (int column = x; column <= x + 1; column++) {
			Tile tile = Main.tile[column, crown];
			if (tile.HasTile && WorldGen.genRand.NextBool())
				tile.IsHalfBlock = true;
		}
	}

	private static void Pillar(int x, int y) {
		int height = WorldGen.genRand.Next(3, 8);
		for (int up = 0; up < height; up++)
			for (int column = x; column < x + 2; column++)
				if (!Main.tile[column, y - up].HasTile && (up < height - 1 || column == x))
					WorldGen.paintWall(column, y - up, PaintID.WhitePaint);
	}

	// Loose roof blocks, never leaving less than four tiles of headroom.
	private static void Sag(int x, int y) {
		if (!TempleDecor.Clear(x - 1, y, 3, 5))
			return;
		TempleBrush.Brick(x, y);
		if (WorldGen.genRand.NextBool())
			TempleBrush.Brick(x + 1, y);
		Tile tile = Main.tile[x, y];
		tile.Slope = WorldGen.genRand.NextBool() ? SlopeType.SlopeUpLeft : SlopeType.SlopeUpRight;
	}
}

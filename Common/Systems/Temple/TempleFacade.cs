using System;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The outside of the temple: painted cornices, a colonnade on every terrace and a pediment on the summit.</summary>
internal static class TempleFacade
{
	private const int Terrace = 6, Bay = 9;

	public static void Raise(TempleMaze maze) {
		var area = maze.Area;
		var tops = new int[area.Width];
		int summit = area.Bottom;
		for (int i = 0; i < area.Width; i++) {
			int y = area.Y;
			while (y < area.Bottom && !(Main.tile[area.X + i, y].HasTile && Main.tile[area.X + i, y].TileType == TileID.LihzahrdBrick))
				y++;
			tops[i] = y;
			summit = Math.Min(summit, y);
		}
		for (int i = 0; i < area.Width; i++)
			if (tops[i] < area.Bottom)
				Ledge(area.X + i, tops[i], i % Bay);
		// Every run of columns standing at the summit gets its own pediment.
		for (int i = 0, run = 0; i <= area.Width; i++) {
			if (i < area.Width && tops[i] == summit) {
				run++;
				continue;
			}
			if (run > 6)
				Pediment(area.X + i - run / 2, summit - Terrace, Math.Min(18, run / 2));
			run = 0;
		}
	}

	private static void Ledge(int x, int top, int bay) {
		for (int y = top - Terrace; y < top; y++) {
			Tile tile = Main.tile[x, y];
			tile.ClearTile();
			tile.LiquidAmount = 0;
			tile.WallType = WallID.JungleUnsafe;
		}
		WorldGen.paintTile(x, top, PaintID.YellowPaint);
		WorldGen.paintTile(x, top + 2, PaintID.BrownPaint);
		if (bay == 0)
			for (int y = top - Terrace + 1; y < top; y++)
				TempleBrush.Column(x, y);
		if (bay is 0 or 1 or Bay - 1)
			TempleBrush.Brick(x, top - Terrace);
	}

	private static void Pediment(int center, int bottom, int half) {
		for (int level = 0; level < half / 2; level++)
			for (int x = center - half + level * 2; x <= center + half - level * 2; x++) {
				TempleBrush.Brick(x, bottom - 1 - level);
				if (Math.Abs(x - center) <= 2 && level is >= 1 and <= 3 || level == 0)
					WorldGen.paintTile(x, bottom - 1 - level, PaintID.YellowPaint);
			}
	}
}

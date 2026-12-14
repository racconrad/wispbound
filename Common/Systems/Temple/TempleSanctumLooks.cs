using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The hall of the sun that would not set. Painted, never re-walled: Golem rages before any other wall.</summary>
internal static class TempleSanctumLooks
{
	private const int Vault = 12;

	public static void Dress(Rectangle room, Rectangle antechamber) {
		int middle = room.Center.X, floor = room.Bottom;
		Arches(room);
		Pilasters(room);
		Sun(middle, room.Y + 22);
		Moon(middle - 36, room.Y + 20, 4);
		Moon(middle + 36, room.Y + 20, -4);
		for (int x = antechamber.X; x < antechamber.Right + TempleSanctum.GateLength; x++)
			for (int y = antechamber.Y; y < antechamber.Bottom; y++)
				if (x % 2 == 0)
					WorldGen.paintWall(x, y, PaintID.RedPaint);
		for (int i = 0; i < 16; i++) {
			TempleBrush.Platform(room.X + 8 + i, floor - 11);
			TempleBrush.Platform(room.Right - 24 + i, floor - 11);
			TempleBrush.Platform(middle - 8 + i, floor - 21);
		}
		Dais(middle, floor);
		TemplePillars.Raise(middle, floor);
		TempleSanctumLights.Dress(room);
	}

	// The ceiling steps down towards the sides, with roots hanging through it.
	private static void Arches(Rectangle room) {
		for (int x = room.X; x < room.Right; x++) {
			float side = (x - room.Center.X) / (room.Width / 2f);
			int drop = (int)(Vault * side * side) / 2 * 2;
			for (int y = room.Y; y < room.Y + drop; y++)
				TempleBrush.Brick(x, y);
			if (x % 5 == 0)
				for (int y = room.Y + drop; y < room.Y + drop + 2 + x % 7; y++)
					WorldGen.PlaceTile(x, y, TileID.VineRope, mute: true);
		}
	}

	private static void Pilasters(Rectangle room) {
		for (int x = room.X + 3; x < room.Right - 3; x++) {
			int column = (x - room.X - 3) % 13;
			for (int y = room.Y; y < room.Bottom; y++)
				if (column < 2 || y == room.Y + Vault + 2)
					WorldGen.paintWall(x, y, PaintID.BrownPaint);
		}
	}

	private static void Sun(int centerX, int centerY) {
		for (int x = -22; x <= 22; x++)
			for (int y = -22; y <= 22; y++) {
				double radius = Math.Sqrt(x * x + y * y), turn = Math.Atan2(y, x) / (Math.PI / 6);
				bool ray = radius is > 16 and <= 22 && Math.Abs(turn - Math.Round(turn)) * radius < 2.2;
				if (ray || radius is <= 14 and >= 11)
					WorldGen.paintWall(centerX + x, centerY + y, PaintID.YellowPaint);
				else if (radius <= 7)
					WorldGen.paintWall(centerX + x, centerY + y, PaintID.OrangePaint);
			}
	}

	private static void Moon(int centerX, int centerY, int bite) {
		for (int x = -8; x <= 8; x++)
			for (int y = -8; y <= 8; y++)
				if (x * x + y * y <= 64 && (x - bite) * (x - bite) + y * y > 45)
					WorldGen.paintWall(centerX + x, centerY + y, PaintID.BluePaint);
	}

	// Three low steps up to the altar.
	private static void Dais(int middle, int floor) {
		for (int step = 0; step < 3; step++)
			for (int x = middle - 9 + step * 3; x <= middle + 9 - step * 3; x++) {
				TempleBrush.Brick(x, floor - 1 - step);
				WorldGen.paintTile(x, floor - 1 - step, step == 2 ? PaintID.YellowPaint : PaintID.BrownPaint);
			}
		int top = floor - 5, left = middle - 1;
		for (int x = 0; x < 3; x++)
			for (int y = 0; y < 2; y++) {
				TempleBrush.Brick(left + x, top + y, TileID.LihzahrdAltar);
				Tile tile = Main.tile[left + x, top + y];
				tile.TileFrameX = (short)(x * 18);
				tile.TileFrameY = (short)(y * 18);
			}
		(GenVars.lAltarX, GenVars.lAltarY) = (left, top);
		TempleSeal.Altar = new Point(left, top);
	}
}

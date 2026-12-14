using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Six more rooms; every world gets them all.</summary>
internal static class AnnexExtraRooms
{
	public static void Crypt(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Paint(room, PaintID.GrayPaint);
		brush.Vault(room, 10);
		for (int x = room.X + 4; x < room.Right - 6; x += 8) {
			brush.Fill(x, floor - 3, 5, 3, TileID.BoneBlock);
			brush.Put(x + 1, floor - 4, ItemID.Tombstone);
		}
		for (int x = room.X; x < room.Right; x++)
			for (int y = room.Y + 6; y < room.Y + 14; y++)
				if (WorldGen.genRand.NextBool(4) && !Main.tile[x, y].HasTile)
					brush.Solid(x, y, TileID.Cobweb);
		AnnexLoot.Crypt(room.Center.X - 1, floor - 5);
	}

	public static void Laboratory(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Panel(room, brush.TileWall);
		for (int x = room.X + 6; x < room.Right - 8; x += 14)
			brush.Window(x, room.Y + 6, 10, PaintID.GreenPaint);
		// Racks of flasks at three heights.
		foreach (int y in new[] { floor - 7, floor - 14, floor - 21 }) {
			for (int x = room.X + 3 + y % 5; x < room.Right - 12; x += 16) {
				brush.Platform(x, y, 9);
				for (int i = 0; i < 9; i += 2)
					brush.Put(x + i, y - 1, ItemID.Bottle);
			}
		}
		brush.Put(room.X + 6, floor - 1, ItemID.AlchemyTable);
		brush.Table(room.Right - 12, floor);
		AnnexLoot.Laboratory(room.Center.X, floor);
	}

	public static void Cistern(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Panel(room, brush.SlabWall);
		brush.Vault(room, 8);
		brush.Water(new Rectangle(room.X, floor - 7, room.Width, 7));
		// Broken pillars to hop across, one of them holding the chest.
		for (int x = room.X + 5, i = 0; x < room.Right - 6; x += 9, i++) {
			int height = 8 + i % 3 * 3;
			brush.Fill(x, floor - height, 3, height, brush.Brick);
			brush.Platform(x - 1, floor - height, 1);
			brush.Platform(x + 3, floor - height, 1);
		}
		for (int y = room.Y; y < floor - 7; y++) {
			brush.Paint(new Rectangle(room.X + 12, y, 2, 1), PaintID.CyanPaint);
			brush.Paint(new Rectangle(room.Right - 14, y, 2, 1), PaintID.CyanPaint);
		}
		AnnexLoot.Cistern(room.X + 5, floor - 8);
	}

	public static void Armory(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Teeth(room, 4, 16);
		for (int x = room.X + 4; x < room.Right - 6; x += 12) {
			brush.Paint(new Rectangle(x, room.Y + 4, 6, room.Height - 4), PaintID.BlackPaint);
			brush.Put(x + 2, floor - 1, ItemID.IronAnvil);
			brush.Put(x + 2, room.Y + 6, ItemID.RaggedBrotherhoodSigil);
		}
		brush.Platform(room.X + 8, floor - 12, room.Width - 16);
		for (int x = room.X + 12; x < room.Right - 12; x += 8)
			brush.Put(x, floor - 13, ItemID.Keg);
		AnnexLoot.Armory(room.Center.X, floor);
	}

	public static void Chapel(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Vault(room, 14);
		byte[] glass = [PaintID.PurplePaint, PaintID.YellowPaint, PaintID.BluePaint];
		for (int x = room.X + 8, i = 0; x < room.Right - 12; x += 9, i++)
			brush.Window(x, room.Y + 9, 18, glass[i % glass.Length]);
		for (int x = room.X + 4; x < room.Center.X; x += 4)
			brush.Chair(x, floor);
		// The altar at the far end, raised on steps.
		int altar = room.Right - 14;
		for (int step = 0; step < 3; step++)
			brush.Fill(altar - 6 + step * 2, floor - 1 - step, 18 - step * 2, 1, brush.Brick);
		brush.Candelabra(altar, floor - 3);
		brush.Candelabra(altar + 8, floor - 3);
		AnnexLoot.Chapel(altar + 3, floor - 3);
	}

	public static void Treasury(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Paint(room, PaintID.YellowPaint);
		brush.Vault(room, 6);
		// Heaps of coin against the pillars.
		for (int center = room.X + 8; center < room.Right - 6; center += 14) {
			for (int x = -4; x <= 4; x++)
				brush.Fill(center + x, floor - (5 - Math.Abs(x)), 1, 5 - Math.Abs(x), TileID.SilverCoinPile);
			brush.Fill(center + 6, room.Y + 3, 2, room.Height - 9, TileID.Sunplate);
		}
		AnnexLoot.Treasury(room.Center.X, floor - 8);
		brush.Platform(room.Center.X - 4, floor - 8, 10);
	}
}

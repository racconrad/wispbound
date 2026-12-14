using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Fills what a room left empty: small buildings, hanging chains and banners, webs, pots and bones.</summary>
internal static class DungeonDecor
{
	private static readonly int[] Banners = [ItemID.MarchingBonesBanner, ItemID.NecromanticSign, ItemID.RustedCompanyStandard,
		ItemID.RaggedBrotherhoodSigil, ItemID.MoltenLegionFlag, ItemID.DiabolicSigil];

	public static void Dress(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		for (int x = room.X + 14; x < room.Right - 20; x += 24)
			Shrine(brush, x, floor);
		for (int x = room.X + 2; x < room.Right - 2; x++) {
			int roof = Roof(x, room);
			if (roof < 0)
				continue;
			if (x % 13 == 3)
				Hang(brush, x, roof);
			else if (x % 17 == 8)
				brush.Put(x, roof, Banners[WorldGen.genRand.Next(Banners.Length)]);
			// Cobwebs gathered under the roof.
			if (WorldGen.genRand.NextBool(6))
				for (int y = roof; y < roof + WorldGen.genRand.Next(1, 4) && !Main.tile[x, y].HasTile; y++)
					brush.Solid(x, y, TileID.Cobweb);
		}
		for (int x = room.X + 2; x < room.Right - 4; x++) {
			if (Main.tile[x, floor - 1].HasTile || !WorldGen.SolidTile(x, floor))
				continue;
			switch (WorldGen.genRand.Next(14)) {
				case 0: WorldGen.PlacePot(x, floor - 1, TileID.Pots, 10 + WorldGen.genRand.Next(3)); break;
				case 1: WorldGen.PlaceSmallPile(x, floor - 1, 6 + WorldGen.genRand.Next(10), 1); break;
				case 2: WorldGen.PlaceTile(x, floor - 1, TileID.LargePiles, mute: true, style: WorldGen.genRand.Next(7)); break;
			}
		}
	}

	// The first open tile under the room's roof.
	private static int Roof(int x, Rectangle room) {
		for (int y = room.Y; y < room.Bottom - 8; y++)
			if (!Main.tile[x, y].HasTile)
				return WorldGen.SolidTile(x, y - 1) ? y : -1;
		return -1;
	}

	private static void Hang(AnnexBrush brush, int x, int roof) {
		int length = WorldGen.genRand.Next(3, 8);
		for (int y = roof; y < roof + length; y++) {
			if (Main.tile[x, y].HasTile)
				return;
			brush.Put(x, y, ItemID.Chain);
		}
		brush.Put(x, roof + length, ItemID.ChainLantern);
	}

	// A roofed niche of brick, open at both sides so it never stands in the way.
	private static void Shrine(AnnexBrush brush, int left, int floor) {
		for (int x = left - 1; x < left + 10; x++)
			for (int y = floor - 8; y < floor; y++)
				if (Main.tile[x, y].HasTile)
					return;
		if (!WorldGen.SolidTile(left, floor) || !WorldGen.SolidTile(left + 8, floor))
			return;
		foreach (int x in new[] { left, left + 8 })
			for (int y = floor - 6; y < floor - 3; y++)
				brush.Solid(x, y, brush.Brick);
		brush.Fill(left, floor - 7, 9, 1, brush.Brick);
		brush.Fill(left + 2, floor - 8, 5, 1, brush.Brick);
		brush.Paint(new Rectangle(left + 1, floor - 6, 7, 6), PaintID.BlackPaint);
		brush.Candelabra(left + 3, floor);
		brush.Put(left + 1, floor - 1, ItemID.Book);
		brush.Put(left + 7, floor - 4, ItemID.Torch);
	}
}

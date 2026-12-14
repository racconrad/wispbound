using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Shrines;

/// <summary>The dressing of a shrine: an arch behind the weapon, falls, broken columns, growth and offerings.</summary>
internal static class ShrineDecor
{
	private const int Half = 7;

	/// <summary>Walls first: nothing here gets in the way of what stands in the room.</summary>
	public static void Backdrop(Point floor, ShrineStyle style) {
		for (int dx = -Half; dx <= Half; dx++)
			for (int y = floor.Y - 10; y < floor.Y; y++) {
				Tile tile = Main.tile[floor.X + dx, y];
				if (tile.HasTile)
					continue;
				int up = floor.Y - y, off = Math.Abs(dx);
				if (off <= 3 && up <= 8 - off * off / 3)
					tile.WallType = style.Niche;
				else if (off == 5)
					tile.WallType = style.Fall;
				// Two columns, broken at different heights.
				else if (off == 7 && up <= (dx < 0 ? 5 : 3))
					tile.WallType = style.Niche;
			}
	}

	public static void Dress(Point floor, ShrineStyle style) {
		for (int dx = -Half; dx <= Half; dx++) {
			int x = floor.X + dx, roof = Roof(x, floor.Y);
			Hanging(x, roof, dx, style);
			int ground = Math.Abs(dx) <= 3 ? floor.Y - 2 : floor.Y - 1;
			if (Main.tile[x, ground].HasTile || Math.Abs(dx) <= 1)
				continue;
			Ground(x, ground, dx, style);
		}
		foreach (int side in new[] { -3, 3 })
			Put(floor.X + side, floor.Y - 2, style.Torch);
		// Cobwebs where the roof meets the walls.
		foreach (int side in new[] { -Half, -Half + 1, Half - 1, Half }) {
			int y = Roof(floor.X + side, floor.Y);
			for (int down = 0; down < 2; down++)
				if (!Main.tile[floor.X + side, y + down].HasTile)
					Main.tile[floor.X + side, y + down].ResetToType(TileID.Cobweb);
		}
	}

	private static int Roof(int x, int floor) {
		int y = floor - 10;
		while (y < floor - 2 && Main.tile[x, y].HasTile)
			y++;
		return y;
	}

	private static void Hanging(int x, int roof, int dx, ShrineStyle style) {
		if (Math.Abs(dx) == 2) {
			for (int down = 0; down < 2 && !Main.tile[x, roof + down].HasTile; down++)
				Put(x, roof + down, ItemID.Chain);
		}
		else if (style.Block is TileID.LivingWood or TileID.Mud) {
			ushort vine = style.Block == TileID.Mud ? TileID.JungleVines : TileID.VineRope;
			for (int down = 0; down < 1 + x % 3 && !Main.tile[x, roof + down].HasTile; down++)
				WorldGen.PlaceTile(x, roof + down, vine, mute: true);
		}
		else if (x % 2 == 0)
			WorldGen.PlaceTight(x, roof);
	}

	private static void Ground(int x, int y, int dx, ShrineStyle style) {
		if (Math.Abs(dx) == 7 && style.Pots > 0)
			WorldGen.PlacePot(x - (dx > 0 ? 1 : 0), y, TileID.Pots, style.Pots + WorldGen.genRand.Next(3));
		else if (style.Floor == TileID.JungleGrass)
			WorldGen.PlaceTile(x, y, TileID.JunglePlants, mute: true, style: WorldGen.genRand.Next(8));
		else if (style.Floor == TileID.Grass)
			WorldGen.PlaceTile(x, y, TileID.Plants, mute: true, style: WorldGen.genRand.Next(6, 45));
		else if (style.Floor is TileID.GreenMoss or TileID.VioletMoss)
			WorldGen.PlaceTile(x, y, TileID.LongMoss, mute: true);
		else
			WorldGen.PlaceSmallPile(x, y, WorldGen.genRand.Next(6), 0);
	}

	private static void Put(int x, int y, int item) {
		Item sample = ContentSamples.ItemsByType[item];
		WorldGen.PlaceTile(x, y, sample.createTile, mute: true, style: sample.placeStyle);
	}
}

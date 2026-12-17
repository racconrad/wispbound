using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Secrets;

// A living tree half buried in the ground: a broken crown, gnarled roots over the grass and a hollow trunk full of water.
internal readonly record struct WellTree(int Trunk, int Show, int Hollow, int Depth)
{
	// Tiles from the trunk's axis to the end of the longest root, and rows under the crown's top.
	private const int Reach = 12, Crown = 8;

	public static WellTree Roll() => new(WorldGen.genRand.Next(6, 9), WorldGen.genRand.Next(8, 13), WorldGen.genRand.Next(2, 4), WorldGen.genRand.Next(4, 7));

	// The water starts two rows over the ground and ends on a floor of wood two rows over the bottom of the trunk.
	private int WaterTop(int ground) => ground - 2;

	public Rectangle Area(int x, int ground) => new(x - Reach, ground - Show - Crown, Reach * 2 + 1, Show + Crown + Depth + 3);

	// The middle of the leaves, found again from the recorded area alone.
	public static Vector2 CrownAt(Rectangle area) => new(area.Center.X * 16f + 8f, (area.Top + Crown - 2) * 16f);

	public void Build(int x, int ground) {
		Rectangle area = Area(x, ground);
		for (int i = area.Left; i < area.Right; i++)
			for (int j = area.Top; j < ground + 1; j++)
				if (Main.tile[i, j].HasTile && !Main.tileSolid[Main.tile[i, j].TileType]) Main.tile[i, j].ClearTile();
		int left = x - Trunk / 2, hollowLeft = left + (Trunk - Hollow) / 2;
		int water = WaterTop(ground), floor = water + Depth;
		for (int i = left; i < left + Trunk; i++) {
			bool inside = i >= hollowLeft && i < hollowLeft + Hollow;
			int top = inside ? ground - Show : ground - Show + WorldGen.genRand.Next(3);
			for (int j = top; j <= floor + 1; j++) {
				Tile tile = Main.tile[i, j];
				tile.WallType = WallID.LivingWood;
				if (inside && j < floor) {
					tile.ClearTile();
					if (j >= water) (tile.LiquidType, tile.LiquidAmount) = (LiquidID.Water, 255);
				}
				else Put(i, j, TileID.LivingWood);
			}
		}
		for (int j = ground - 2; j <= ground; j++) {
			Put(left - 1, j, TileID.LivingWood);
			Put(left + Trunk, j, TileID.LivingWood);
		}
		for (int side = -1; side <= 1; side += 2)
			for (int root = 0; root < 2; root++) Root(side < 0 ? left - 2 : left + Trunk + 1, side, WorldGen.genRand.Next(4, Reach - Trunk / 2 - 1), ground);
		Leaves(x, ground - Show - 2, hollowLeft);
		WorldGen.RangeFrame(area.Left - 1, area.Top - 1, area.Right + 1, area.Bottom + 1);
		GenVars.structures?.AddProtectedStructure(area, 6);
	}

	// A root wanders along the surface, high by the trunk and flat at its tip, and bites a tile into the ground.
	private static void Root(int from, int side, int length, int ground) {
		int rise = 3;
		for (int k = 0; k < length; k++) {
			int i = from + side * k;
			int surface = Surface(i, ground);
			rise = k >= length - 1 ? 1 : Math.Clamp(rise + WorldGen.genRand.Next(-1, 2) - (k > length / 2 ? 1 : 0), 1, 3);
			for (int j = surface - rise + 1; j <= surface + 1; j++) Put(i, j, TileID.LivingWood);
		}
	}

	private static int Surface(int i, int ground) {
		for (int j = ground - 8; j < ground + 8; j++)
			if (WorldGen.SolidTile(i, j)) return j;
		return ground;
	}

	// An ellipse of leaves with holes in it, never over the opening of the hollow.
	private void Leaves(int x, int y, int hollowLeft) {
		for (int i = x - 8; i <= x + 8; i++)
			for (int j = y - 5; j <= y + 5; j++) {
				float d = (i - x) * (i - x) / 64f + (j - y) * (j - y) / 25f;
				bool opening = i >= hollowLeft && i < hollowLeft + Hollow;
				if (d <= 1f && !opening && !Main.tile[i, j].HasTile && WorldGen.genRand.NextFloat() < 0.78f - 0.3f * d) Put(i, j, TileID.LeafBlock);
			}
	}

	private static void Put(int i, int j, ushort type) {
		Tile tile = Main.tile[i, j];
		tile.ClearTile();
		tile.HasTile = true;
		tile.TileType = type;
	}
}

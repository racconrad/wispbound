using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Shrines;

/// <summary>A buried mahogany giant in an overgrown hollow, its roots closing over the jungle shrine.</summary>
internal static class ShrineGreatTree
{
	public const int HalfWidth = 14, Height = 22;

	/// <summary>The hollow, sitting right on top of the shrine's footprint.</summary>
	public static Rectangle Area(Rectangle shrine) =>
		new(shrine.Center.X - HalfWidth, shrine.Top - Height, HalfWidth * 2 + 1, Height);

	public static void Raise(Rectangle shrine) {
		Rectangle area = Area(shrine);
		Vector2 middle = new(area.Center.X, area.Center.Y);
		for (int x = area.Left; x < area.Right; x++)
			for (int y = area.Top; y < area.Bottom; y++) {
				float dx = (x - middle.X) / HalfWidth, dy = (y - middle.Y) / (Height / 2f);
				Tile tile = Main.tile[x, y];
				tile.ClearEverything();
				tile.WallType = WallID.JungleUnsafe;
				if (dx * dx + dy * dy < 0.85f && y < area.Bottom - 2)
					continue;
				tile.HasTile = true;
				tile.TileType = TileID.Mud;
			}
		Grass(area);
		Trunk(area);
		Crown(area);
		for (int x = area.Left + 2; x < area.Right - 2; x++)
			for (int y = area.Top + 2; y < area.Bottom - 1; y++) {
				if (Main.tile[x, y].HasTile || !WorldGen.SolidTile(x, y + 1) || Main.tile[x, y + 1].TileType != TileID.JungleGrass)
					continue;
				if (x % 5 == 0)
					WorldGen.PlaceJunglePlant(x, y, TileID.PlantDetritus, WorldGen.genRand.Next(6), 0);
				else
					WorldGen.PlaceTile(x, y, TileID.JunglePlants, mute: true, style: WorldGen.genRand.Next(8));
			}
		GenVars.structures.AddProtectedStructure(area, 2);
	}

	private static void Grass(Rectangle area) {
		for (int x = area.Left + 1; x < area.Right - 1; x++)
			for (int y = area.Top + 1; y < area.Bottom - 1; y++) {
				if (!Main.tile[x, y].HasTile || !(!Main.tile[x, y - 1].HasTile || !Main.tile[x, y + 1].HasTile))
					continue;
				Main.tile[x, y].TileType = TileID.JungleGrass;
				for (int down = 1; down < x % 5 && !Main.tile[x, y + down].HasTile; down++)
					WorldGen.PlaceTile(x, y + down, TileID.JungleVines, mute: true);
			}
	}

	private static void Trunk(Rectangle area) {
		for (int y = area.Top + 6; y < area.Bottom; y++) {
			// Wider at the foot, where the roots spread.
			int half = y > area.Bottom - 5 ? 2 + (y - (area.Bottom - 5)) * 2 : 2;
			for (int x = area.Center.X - half; x <= area.Center.X + half; x++) {
				Tile tile = Main.tile[x, y];
				tile.ClearTile();
				tile.HasTile = true;
				tile.TileType = TileID.LivingMahogany;
			}
		}
	}

	private static void Crown(Rectangle area) {
		for (int x = -10; x <= 10; x++)
			for (int y = -5; y <= 5; y++) {
				if (x * x / 100f + y * y / 25f > 1f)
					continue;
				Tile tile = Main.tile[area.Center.X + x, area.Top + 7 + y];
				if (tile.HasTile && tile.TileType == TileID.LivingMahogany)
					continue;
				tile.ClearTile();
				tile.HasTile = true;
				tile.TileType = TileID.LivingMahoganyLeaves;
			}
	}
}

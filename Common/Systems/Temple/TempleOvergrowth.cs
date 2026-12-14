using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Jungle grass breaking through floors and roofs, with its plants and vines.</summary>
internal static class TempleOvergrowth
{
	public static void Grow(int x, int y) {
		// Patches, not a carpet. Only the surface turns to earth, so no floor can be dug through.
		if (TempleDecor.Brick(x, y + 1) && TempleDecor.Brick(x, y + 2) && (x + y * 3) / 4 % 3 != 0) {
			Turf(x, y + 1);
			if (WorldGen.genRand.NextBool(5))
				WorldGen.PlaceJunglePlant(x, y, TileID.PlantDetritus, WorldGen.genRand.Next(6), 0);
			else if (WorldGen.genRand.NextBool(2))
				WorldGen.PlaceTile(x, y, TileID.JunglePlants, mute: true, style: WorldGen.genRand.Next(8));
		}
		else if (TempleDecor.Brick(x, y - 1) && TempleDecor.Brick(x, y - 2) && (x * 3 + y) / 5 % 3 == 0) {
			Turf(x, y - 1);
			int length = WorldGen.genRand.Next(1, 4);
			for (int down = 0; down < length && !Main.tile[x, y + down].HasTile; down++)
				WorldGen.PlaceTile(x, y + down, TileID.JungleVines, mute: true);
		}
	}

	private static void Turf(int x, int y) {
		TempleBrush.Brick(x, y, TileID.Mud);
		WorldGen.PlaceTile(x, y, TileID.JungleGrass, mute: true, forced: true);
	}
}

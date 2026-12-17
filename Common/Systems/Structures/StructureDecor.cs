using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Structures;

// The loose dressing of a plan, placed once its blocks and furniture stand.
internal static class StructureDecor
{
	public static void Place(char cell, int i, int j, StructureStyle style) {
		switch (cell) {
			case 'K': StructureBuilder.Set(i, j, TileID.Chain); break;
			case 'W': StructureBuilder.Set(i, j, TileID.Cobweb); break;
			case 'R': WorldGen.PlaceTile(i, j, TileID.MinecartTrack, true, true); break;
			case 'T': WorldGen.PlaceTight(i, j); break;
			case 'O': WorldGen.PlaceSmallPile(i, j, WorldGen.genRand.Next(6, 16), 1); break;
			case 'S' or 's':
				if (style.Plant == TileID.Plants) Flower(i, j);
				else WorldGen.PlaceTile(i, j, style.Plant, true, true);
				break;
			case 'V': Vine(i, j, style.Vine); break;
			case 'Y': WorldGen.PlaceTile(i, j, TileID.Torches, true, true, style: style.Torch); break;
		}
	}

	// Forest plants are set by hand. Frames 6 to 15 are flowers, with the mushroom among them.
	public static void Flower(int i, int j) {
		StructureBuilder.Set(i, j, TileID.Plants);
		Main.tile[i, j].TileFrameX = (short)(WorldGen.genRand.Next(6, 16) * 18);
		Main.tile[i, j].TileFrameY = 0;
	}

	private static void Vine(int i, int j, ushort type) {
		if (!Main.tile[i, j - 1].HasTile) return;
		int length = WorldGen.genRand.Next(1, 3);
		for (int y = j; y < j + length && !Main.tile[i, y].HasTile; y++)
			StructureBuilder.Set(i, y, type);
	}
}

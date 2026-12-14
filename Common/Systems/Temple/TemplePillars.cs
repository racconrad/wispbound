using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Tiles.Temple;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Lays the cells that take a click behind each pillar; the pillar itself is drawn over them.</summary>
internal static class TemplePillars
{
	public const int Apart = 13;
	private const int Half = 4, Height = 11;

	public static void Raise(int middle, int floor) {
		Pillar(middle - Apart, floor, (ushort)ModContent.TileType<SunPillar>());
		Pillar(middle + Apart, floor, (ushort)ModContent.TileType<MoonPillar>());
	}

	private static void Pillar(int center, int floor, ushort type) {
		for (int y = floor - Height; y < floor; y++)
			for (int x = center - Half; x <= center + Half; x++) {
				Tile tile = Main.tile[x, y];
				// The dais reaches under the pillar's foot and stays.
				if (tile.HasTile)
					continue;
				tile.HasTile = true;
				tile.TileType = type;
				tile.TileFrameX = SealPillar.Shaft;
				tile.TileFrameY = 0;
			}
	}
}

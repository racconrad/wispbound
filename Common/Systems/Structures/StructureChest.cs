using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Structures;

/// <summary>A themed chest placed during worldgen: every listed item, plus a random pick from the rare ones.</summary>
internal static class StructureChest
{
	// Containers styles.
	public const int Gold = 1, RichMahogany = 8, Frozen = 11, Pearlwood = 9, LivingWood = 12, Webbed = 15, Lihzahrd = 16, Water = 17;

	public static void Place(int left, int floor, int style, (int item, int min, int max)[] loot, int[] rare = null) {
		// The chest needs two free tiles on solid ground, whatever was decorated there before.
		for (int x = left; x < left + 2; x++) {
			Tile ground = Main.tile[x, floor];
			if (!WorldGen.SolidTile(x, floor)) {
				ground.HasTile = true;
				ground.TileType = TileID.Platforms;
			}
			for (int y = floor - 2; y < floor; y++) {
				Tile tile = Main.tile[x, y];
				tile.ClearTile();
			}
		}
		int index = WorldGen.PlaceChest(left, floor - 1, TileID.Containers, false, style);
		if (index < 0)
			return;
		Chest chest = Main.chest[index];
		int slot = 0;
		if (rare != null)
			chest.item[slot++].SetDefaults(rare[WorldGen.genRand.Next(rare.Length)]);
		foreach ((int item, int min, int max) in loot) {
			chest.item[slot].SetDefaults(item);
			chest.item[slot++].stack = WorldGen.genRand.Next(min, max + 1);
		}
	}
}

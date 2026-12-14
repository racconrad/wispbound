using System;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Fae;

// What makes a grotto worth the trip: gem and ore veins under its floor, loose gems on it and a life crystal.
internal static class FaeGrottoTreasure
{
	private static readonly ushort[] Gems = { TileID.Amethyst, TileID.Topaz, TileID.Sapphire, TileID.Emerald, TileID.Ruby, TileID.Diamond };

	public static void Bury(int cx, int cy, int rx, int ry, int floorY) {
		for (int i = 0; i < 8; i++) Vein(cx, cy, rx, ry, floorY, Gems[WorldGen.genRand.Next(Gems.Length)], 3);
		for (int i = 0; i < 4; i++) {
			int ore = i % 2 == 0 ? WorldGen.SavedOreTiers.Gold : WorldGen.SavedOreTiers.Silver;
			Vein(cx, cy, rx, ry, floorY, (ushort)ore, 5);
		}
		// Exposed gems: styles 0 to 5 follow the order of the list above.
		for (int i = 0; i < 10; i++) {
			int x = cx + WorldGen.genRand.Next(-rx + 5, rx - 4);
			if (Math.Abs(x - cx) > 9) WorldGen.PlaceTile(x, floorY - 1, TileID.ExposedGems, mute: true, style: WorldGen.genRand.Next(Gems.Length));
		}
		WorldGen.AddLifeCrystal(cx - 9, floorY - 2);
	}

	// Veins only replace what is already solid, below the three rows that make the floor.
	private static void Vein(int cx, int cy, int rx, int ry, int floorY, ushort type, int size) {
		int x = cx + WorldGen.genRand.Next(-rx * 2 / 3, rx * 2 / 3 + 1);
		int y = WorldGen.genRand.Next(floorY + 3, Math.Max(floorY + 4, cy + ry + 2));
		WorldGen.TileRunner(x, y, size, WorldGen.genRand.Next(2, 5), type);
	}
}

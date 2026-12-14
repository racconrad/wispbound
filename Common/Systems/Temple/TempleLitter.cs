using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Breakable remains: temple pots, fallen stonework, bones, idols and cobwebs.</summary>
internal static class TempleLitter
{
	private static readonly int[] Idols = [ItemID.LihzahrdStatue, ItemID.LihzahrdGuardianStatue, ItemID.LihzahrdWatcherStatue];

	public static void Drop(int x, int y) {
		if (TempleDecor.Brick(x, y - 1) && WorldGen.genRand.NextBool(6)) {
			Main.tile[x, y].ResetToType(TileID.Cobweb);
			return;
		}
		if (!WorldGen.SolidTile(x, y + 1))
			return;
		switch (WorldGen.genRand.Next(16)) {
			case 0 or 1: WorldGen.PlacePot(x, y, TileID.Pots, 28 + WorldGen.genRand.Next(3)); break;
			case 2 or 3: WorldGen.PlaceTile(x, y, TileID.LargePiles2, mute: true, style: 18 + WorldGen.genRand.Next(3)); break;
			case 4: WorldGen.PlaceTile(x, y, TileID.LargePiles, mute: true, style: WorldGen.genRand.Next(7)); break;
			case 5 or 6: WorldGen.PlaceSmallPile(x, y, WorldGen.genRand.Next(6), 1); break;
			case 7 when WorldGen.genRand.NextBool(3): TempleBrush.Put(x, y, Idols[WorldGen.genRand.Next(Idols.Length)]); break;
		}
	}
}

using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>A rare lantern in the corridors: the temple is meant to be dark.</summary>
internal static class TempleLights
{
	public static void Hang(int x, int y) {
		if (TempleDecor.Brick(x, y - 1) && WorldGen.genRand.NextBool(150))
			TempleBrush.Put(x, y, ItemID.LihzahrdLantern);
	}
}

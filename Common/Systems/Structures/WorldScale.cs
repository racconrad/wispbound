using Terraria;

namespace Wispbound.Common.Systems.Structures;

// How many of something a world gets: a random share that grows with its size.
internal static class WorldScale
{
	public static int Roll((int min, int max) small, (int min, int max) medium, (int min, int max) large) {
		(int min, int max) = Main.maxTilesX < 5200 ? small : Main.maxTilesX < 7400 ? medium : large;
		return WorldGen.genRand.Next(min, max + 1);
	}
}

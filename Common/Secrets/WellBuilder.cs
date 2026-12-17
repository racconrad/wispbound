using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Secrets;

// The wishing tree on the surface, a walk from the spawn.
internal static class WellBuilder
{
	public static void Build() {
		for (int tries = 0; tries < 600; tries++) {
			int x = Main.spawnTileX + WorldGen.genRand.Next(50, 200) * (WorldGen.genRand.NextBool() ? 1 : -1);
			int y = Main.spawnTileY - 60;
			if (!WorldGen.InWorld(x, y, 60)) continue;
			while (y < Main.worldSurface && !WorldGen.SolidTile(x, y)) y++;
			WellTree tree = WellTree.Roll();
			Rectangle area = tree.Area(x, y);
			// Level enough at both ends that neither side is left hanging or walled in.
			if (!Level(area.Left, y) || !Level(area.Right - 1, y) || !SecretSites.Safe(area) || !SecretSites.Dry(area)) continue;
			tree.Build(x, y);
			WellSite.Add(area);
			return;
		}
	}

	private static bool Level(int x, int ground) {
		for (int j = ground - 3; j <= ground + 3; j++)
			if (WorldGen.SolidTile(x, j)) return j > ground - 3;
		return false;
	}
}

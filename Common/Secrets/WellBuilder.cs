using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Secrets;

// The old well on the surface, a walk from the spawn.
internal static class WellBuilder
{
	public static void Build() {
		string[] plan = SecretPlans.Well;
		for (int tries = 0; tries < 600; tries++) {
			int x = Main.spawnTileX + WorldGen.genRand.Next(50, 200) * (WorldGen.genRand.NextBool() ? 1 : -1);
			int y = Main.spawnTileY - 60;
			while (y < Main.worldSurface && !WorldGen.SolidTile(x, y)) y++;
			var area = new Rectangle(x - plan[0].Length / 2, y - SecretPlans.Ground, plan[0].Length, plan.Length);
			// Level enough at both ends that neither side is left hanging or walled in.
			if (!Level(area.Left, y) || !Level(area.Right - 1, y) || !SecretSites.Safe(area)) continue;
			StructureBuilder.Build(plan, SecretStyles.Well, area);
			return;
		}
	}

	private static bool Level(int x, int ground) {
		for (int j = ground - 3; j <= ground + 3; j++)
			if (WorldGen.SolidTile(x, j)) return j > ground - 3;
		return false;
	}
}

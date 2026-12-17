using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Secrets;

// A shrine just over the infernal barrier, under the spawn or as near to it as the ground allows.
internal static class GateBuilder
{
	public static void Build() {
		string[] plan = SecretPlans.Gate;
		int width = plan[0].Length, top = Main.UnderworldLayer - 2 - plan.Length;
		// Dry ground first, so lava does not pour through the doorways.
		foreach (bool dry in new[] { true, false })
			for (int step = 0; step < 1200; step += 6)
				foreach (int side in new[] { 1, -1 }) {
					var area = new Rectangle(Main.spawnTileX + side * step - width / 2, top, width, plan.Length);
					if (!SecretSites.Safe(area) || dry && !SecretSites.Dry(area)) continue;
					StructureBuilder.Build(plan, SecretStyles.Gate, area);
					WellSite.Add(area);
					return;
				}
	}
}

using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Common.Config;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Underworld;

/// <summary>Anchored bridges over the underworld's chasms and lava lakes, with a tower at each end: footing for the fight.</summary>
public class UnderworldBridges : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		if (!WispboundWorldConfig.Now.UnderworldBridges) return;
		int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
		tasks.Insert(index < 0 ? tasks.Count : index, new PassLegacy("Wispbound Underworld Bridges", (_, _) => Build()));
	}

	private static void Build() {
		var rand = WorldGen.genRand;
		int wanted = WorldScale.Roll((6, 8), (8, 10), (10, 12)), made = 0;
		for (int attempt = 0; attempt < 12000 && made < wanted; attempt++) {
			BridgeSpan span = BridgeSpan.TryFind(rand.Next(100, Main.maxTilesX - 100), rand.Next(Main.UnderworldLayer + 25, Main.maxTilesY - 70));
			if (span == null) continue;
			var area = span.Area;
			if (!WorldGen.InWorld(area.Left, area.Top, 20) || !WorldGen.InWorld(area.Right, area.Bottom, 10)) continue;
			if (GenVars.structures != null && !GenVars.structures.CanPlace(area, 4)) continue;
			BridgeWorks.Build(span);
			GenVars.structures?.AddProtectedStructure(area, 4);
			made++;
		}
	}
}

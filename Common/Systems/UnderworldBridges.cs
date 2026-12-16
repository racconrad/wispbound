using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Common.Config;

namespace Wispbound.Common.Systems;

/// <summary>Broken stretches of old bridge across the underworld: footing for the fight, never a road.</summary>
public class UnderworldBridges : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		if (!WispboundWorldConfig.Now.UnderworldBridges) return;
		int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
		tasks.Insert(index < 0 ? tasks.Count : index, new PassLegacy("Wispbound Underworld Bridges", (_, _) => Build()));
	}

	private static void Build() {
		var rand = WorldGen.genRand;
		for (int x = 60; x < Main.maxTilesX - 80; x += rand.Next(45, 75)) {
			int width = rand.Next(7, 15);
			// A few heights are tried, so ruins and ash already there are left alone.
			for (int attempt = 0; attempt < 8; attempt++) {
				int y = Main.maxTilesY - rand.Next(125, 155);
				if (!Clear(x, y, width)) continue;
				Lay(x, y, width);
				break;
			}
		}
	}

	private static bool Clear(int left, int y, int width) {
		for (int i = left - 2; i < left + width + 2; i++)
			for (int j = y - 6; j <= y + 3; j++)
				if (Main.tile[i, j].HasTile || Main.tile[i, j].LiquidAmount > 0) return false;
		return true;
	}

	private static void Lay(int left, int y, int width) {
		// One bite out of the longer ones, and stumps of the supports under the ends.
		int gap = width > 10 ? WorldGen.genRand.Next(3, width - 3) : -1;
		for (int i = 0; i < width; i++)
			if (i != gap) WorldGen.PlaceTile(left + i, y, TileID.ObsidianBrick, true, true);
		foreach (int column in new[] { left + 1, left + width - 2 })
			for (int drop = 1, depth = WorldGen.genRand.Next(3); drop <= depth; drop++)
				WorldGen.PlaceTile(column, y + drop, TileID.ObsidianBrick, true, true);
	}
}

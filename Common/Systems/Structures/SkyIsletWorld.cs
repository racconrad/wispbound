using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Structures;

// Little clouds scattered between the floating islands, some with a shrine, some with just a rain pool of a puff.
public class SkyIsletWorld : ModSystem
{
	public override void PostWorldGen() {
		if (!WorldFeatures.BiomeStructures) return;
		int wanted = WorldScale.Roll((2, 4), (3, 6), (5, 8)), made = 0;
		int top = 80, bottom = Math.Max(top + 20, (int)(Main.worldSurface * 0.45));
		for (int attempt = 0; attempt < 6000 && made < wanted; attempt++) {
			int x = WorldGen.genRand.Next(300, Main.maxTilesX - 300), y = WorldGen.genRand.Next(top, bottom);
			bool shrine = made % 3 == 0;
			string[] plan = StructureStyle.Sky.Layout();
			int rx = shrine ? plan[0].Length / 2 + 3 : WorldGen.genRand.Next(6, 13);
			Rectangle area = new(x - rx - 4, y - plan.Length - 4, rx * 2 + 8, plan.Length + 14);
			if (!Empty(area)) continue;
			Cloud(x, y, rx, WorldGen.genRand.Next(3, 6));
			if (shrine) StructureBuilder.Build(plan, StructureStyle.Sky, StructureBuilder.Area(plan, x, y));
			WorldGen.RangeFrame(area.Left, area.Top, area.Right, area.Bottom);
			GenVars.structures.AddProtectedStructure(area);
			made++;
		}
		Mod.Logger.Info($"Structures, sky clouds: {made}/{wanted}");
	}

	private static bool Empty(Rectangle area) {
		if (!WorldGen.InWorld(area.Left, area.Top, 20) || !WorldGen.InWorld(area.Right, area.Bottom, 20) || !GenVars.structures.CanPlace(area, 10))
			return false;
		for (int i = area.Left; i < area.Right; i++)
			for (int j = area.Top; j < area.Bottom; j++)
				if (Main.tile[i, j].HasTile || Main.tile[i, j].WallType != WallID.None) return false;
		return true;
	}

	// Flat on top, round and ragged underneath.
	private static void Cloud(int x, int y, int rx, int depth) {
		for (int dx = -rx; dx <= rx; dx++) {
			int height = (int)Math.Round(depth * Math.Sqrt(1.0 - dx * dx / (double)(rx * rx))) + WorldGen.genRand.Next(0, 2);
			for (int dy = 0; dy <= height; dy++)
				WorldGen.PlaceTile(x + dx, y + dy, TileID.Cloud, true, true);
		}
	}
}

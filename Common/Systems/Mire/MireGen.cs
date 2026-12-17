using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Mire;

// A huge round swamp in the deep jungle: the arena Plantera is meant to be fought in, dressed as a bog.
public class MireGen : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
		tasks.Insert(index < 0 ? tasks.Count : index, new PassLegacy("Wispbound Mire", Build));
	}

	private static void Build(GenerationProgress progress, GameConfiguration configuration) {
		if (Main.maxTilesX < 1200) return;
		int r = MireShape.Fit(MireShape.Radius(Main.maxTilesX), GenVars.jungleMaxX - GenVars.jungleMinX - 40, Main.UnderworldLayer - (int)Main.rockLayer - 60);
		if (r == 0 || Find(r) is not Point centre) return;
		MireWorld.Centre = centre;
		MireWorld.Radius = r;
		float a = WorldGen.genRand.NextFloat(6.28f), b = WorldGen.genRand.NextFloat(6.28f);
		Carve(centre, r, a, b);
		MireDecor.Roots(centre, r, a, b);
		MireDecor.Islands(centre, r);
		MireDecor.Ledges(centre, r);
		MireDecor.Dress(centre, r, a, b);
		int reach = MireShape.Reach(r) + 2;
		WorldGen.RangeFrame(centre.X - reach, centre.Y - reach, centre.X + reach, centre.Y + reach);
	}

	// Deep jungle, underground, clear of the temple and other structures, mostly mud.
	private static Point? Find(int r) {
		int reach = MireShape.Reach(r);
		int minX = GenVars.jungleMinX + reach + 20, maxX = GenVars.jungleMaxX - reach - 20;
		int minY = (int)Main.rockLayer + reach + 20, maxY = Main.UnderworldLayer - reach - 40;
		if (maxX < minX || maxY < minY) return null;
		Rectangle temple = new(GenVars.tLeft - 40, GenVars.tTop - 40, GenVars.tRight - GenVars.tLeft + 80, GenVars.tBottom - GenVars.tTop + 80);
		for (int tries = 0; tries < 1500; tries++) {
			int x = WorldGen.genRand.Next(minX, maxX + 1), y = WorldGen.genRand.Next(minY, maxY + 1);
			Rectangle area = new(x - reach, y - reach, reach * 2, reach * 2);
			if (area.Intersects(temple)) continue;
			if (GenVars.structures != null && !GenVars.structures.CanPlace(area, 10)) continue;
			int mud = 0, samples = 0;
			for (int i = area.Left; i < area.Right; i += 5)
				for (int j = area.Top; j < area.Bottom; j += 5, samples++)
					if (Main.tile[i, j].HasTile && Main.tile[i, j].TileType is TileID.Mud or TileID.JungleGrass) mud++;
			if (mud < samples * 0.35f) continue;
			GenVars.structures?.AddProtectedStructure(area, 10);
			return new Point(x, y);
		}
		return null;
	}

	// The disc is air above the mud bed and water under the water line; a mud lining three tiles thick seals the rim.
	private static void Carve(Point centre, int r, float a, float b) {
		int reach = MireShape.Reach(r), water = centre.Y + MireShape.WaterLine(r);
		for (int dx = -reach; dx <= reach; dx++) {
			int bed = centre.Y + MireShape.Bed(r, MireShape.Noise(dx, a, b));
			for (int dy = -reach; dy <= reach; dy++) {
				int y = centre.Y + dy;
				Tile tile = Main.tile[centre.X + dx, y];
				if (MireShape.Inside(r, dx, dy, a, b) && y < bed) {
					tile.ClearTile();
					if (y > water) (tile.LiquidType, tile.LiquidAmount) = (LiquidID.Water, 255);
					else tile.LiquidAmount = 0;
				}
				else if (MireShape.Inside(r, dx, dy, a, b, 3)) {
					tile.HasTile = true;
					tile.TileType = TileID.Mud;
					tile.Slope = SlopeType.Solid;
					tile.IsHalfBlock = false;
					tile.LiquidAmount = 0;
				}
			}
		}
	}
}

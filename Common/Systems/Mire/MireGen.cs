using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.GameContent.Generation;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Mire;

// A huge swamp in the deep jungle: the arena Plantera is meant to be fought in, dressed as a bog.
public class MireGen : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) =>
		tasks.Add(new PassLegacy("Wispbound Mire", Build));

	private static void Build(GenerationProgress progress, GameConfiguration configuration) {
		if (Main.maxTilesX < 1200) return;
		Point? at = Find();
		if (at is not Point centre) return;
		MireWorld.Centre = centre;
		float a = WorldGen.genRand.NextFloat(6.28f), b = WorldGen.genRand.NextFloat(6.28f);
		for (int dx = -MireShape.Rx; dx <= MireShape.Rx; dx++) {
			float noise = MireShape.Noise(dx, a, b);
			Column(centre, dx, noise);
		}
		for (int dx = -MireShape.Rx; dx <= MireShape.Rx; dx++) Dress(centre, dx, MireShape.Noise(dx, a, b));
		foreach (int row in MireShape.PlatformRows) Platforms(centre, row);
	}

	// Deep jungle, underground, clear of the temple and other structures, mostly mud.
	private static Point? Find() {
		int minX = GenVars.jungleMinX + MireShape.Rx + 20, maxX = GenVars.jungleMaxX - MireShape.Rx - 20;
		if (maxX <= minX) return null;
		for (int tries = 0; tries < 600; tries++) {
			int x = WorldGen.genRand.Next(minX, maxX), y = WorldGen.genRand.Next((int)Main.rockLayer + 40, Main.UnderworldLayer - 70 - MireShape.Ry);
			Rectangle area = new(x - MireShape.Rx, y - MireShape.Ry, MireShape.Rx * 2, MireShape.Ry * 2);
			if (area.Intersects(new Rectangle(GenVars.tLeft - 40, GenVars.tTop - 40, GenVars.tRight - GenVars.tLeft + 80, GenVars.tBottom - GenVars.tTop + 80))) continue;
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

	private static void Column(Point centre, int dx, float noise) {
		if (!MireShape.Carves(dx)) return;
		int top = centre.Y + MireShape.Ceiling(dx, noise), bed = centre.Y + MireShape.Bed(noise), bottom = centre.Y + MireShape.Bottom(dx);
		int x = centre.X + dx;
		for (int y = top; y <= bottom; y++) {
			Tile tile = Main.tile[x, y];
			if (y < bed) {
				tile.ClearTile();
				if (y > centre.Y + MireShape.WaterLine) (tile.LiquidType, tile.LiquidAmount) = (LiquidID.Water, 255);
				else tile.LiquidAmount = 0;
			}
			else {
				tile.HasTile = true;
				tile.TileType = TileID.Mud;
				tile.LiquidAmount = 0;
			}
		}
	}

	private static void Dress(Point centre, int dx, float noise) {
		if (!MireShape.Carves(dx)) return;
		int x = centre.X + dx, top = centre.Y + MireShape.Ceiling(dx, noise), bed = centre.Y + MireShape.Bed(noise);
		Main.tile[x, bed].TileType = bed <= centre.Y + MireShape.WaterLine ? TileID.JungleGrass : TileID.Mud;
		Main.tile[x, top - 1].TileType = TileID.JungleGrass;
		if (bed <= centre.Y + MireShape.WaterLine && WorldGen.genRand.NextBool(3))
			WorldGen.PlaceTile(x, bed - 1, TileID.JunglePlants, true, false, -1, WorldGen.genRand.Next(8));
		if (WorldGen.genRand.NextBool(2))
			for (int y = top, length = WorldGen.genRand.Next(3, 11); y < top + length && !Main.tile[x, y].HasTile; y++)
				WorldGen.PlaceTile(x, y, TileID.JungleVines, true, true);
	}

	// Rich mahogany ledges over the water, in short runs.
	private static void Platforms(Point centre, int row) {
		for (int dx = -80; dx < 80; dx += WorldGen.genRand.Next(10, 22)) {
			int length = WorldGen.genRand.Next(8, 18), y = centre.Y + row + WorldGen.genRand.Next(-2, 3);
			for (int i = 0; i < length; i++)
				if (!Main.tile[centre.X + dx + i, y].HasTile && !Main.tile[centre.X + dx + i, y - 1].HasTile)
					WorldGen.PlaceTile(centre.X + dx + i, y, TileID.Platforms, true, true, -1, 2);
		}
	}
}

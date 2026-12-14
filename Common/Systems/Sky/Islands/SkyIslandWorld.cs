using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Common.Systems.Sky.Islands.Designs;

namespace Wispbound.Common.Systems.Sky.Islands;

// Swaps the game's floating islands for the mod's: as many islands and chests as it made, in the same places.
public class SkyIslandWorld : ModSystem
{
	private static readonly (int X, int Y)[] Nudges = { (0, 0), (0, -10), (0, 10), (-20, 0), (20, 0), (0, 22) };

	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		int houses = tasks.FindIndex(task => task.Name == "Floating Island Houses");
		if (houses >= 0 && WorldFeatures.SkyIslands)
			tasks.Insert(houses + 1, new PassLegacy("Wispbound: sky islands", Reshape));
	}

	private void Reshape(GenerationProgress progress, GameConfiguration configuration) {
		// These seeds lay the sky out their own way.
		if (Main.remixWorld || Main.zenithWorld || WorldGen.notTheBees) return;
		var houses = new List<(Point At, IslandLoot Loot)>();
		var lakes = new List<Point>();
		for (int i = 0; i < GenVars.numIslandHouses; i++) {
			var at = new Point(GenVars.floatingIslandHouseX[i], GenVars.floatingIslandHouseY[i]);
			IslandLoot loot = VanillaIsland.Remove(at.X, at.Y);
			if (GenVars.skyLake[i]) lakes.Add(at);
			else houses.Add((at, loot ?? IslandLoot.Fallback()));
		}

		// Each large design tries every free place; one that fits nowhere gives its turn to another.
		var open = houses.OrderBy(_ => WorldGen.genRand.Next()).ToList();
		int large = 0;
		foreach (var (theme, design) in IslandCatalog.Large.OrderBy(_ => WorldGen.genRand.Next()).ToList()) {
			if (large == IslandCatalog.LargePerWorld) break;
			int place = open.FindIndex(house => Build(design, house.At, house.Loot, theme, false));
			if (place < 0) continue;
			open.RemoveAt(place);
			large++;
		}
		int variant = WorldGen.genRand.Next(MiniTemple.Variants);
		foreach ((Point at, IslandLoot loot) in open) {
			int kind = variant++;
			Build(r => MiniTemple.Build(r, kind % MiniTemple.Variants), at, loot, IslandTheme.Temple, true);
		}
		foreach (Point at in lakes) Build(SkyPond.Build, at, null, IslandTheme.Pond, true);
		Mod.Logger.Info($"Sky islands: {houses.Count} with chest ({large} large), {lakes.Count} lakes");
	}

	/// <summary>Builds near the spot; <paramref name="must"/> builds on it even when nothing is free.</summary>
	private static bool Build(Func<Random, IslandPlan> design, Point at, IslandLoot loot, IslandTheme theme, bool must) {
		IslandPlan plan = design(new Random(WorldGen.genRand.Next()));
		foreach ((int dx, int dy) in Nudges) {
			Rectangle area = Area(plan, at.X + dx, at.Y + dy);
			if (!Free(plan, area)) continue;
			Raise(plan, area, loot, theme);
			return true;
		}
		if (must) Raise(plan, Area(plan, at.X, at.Y), loot, theme);
		return must;
	}

	private static Rectangle Area(IslandPlan plan, int x, int y) => new(
		Math.Clamp(x - plan.Anchor.X, 45, Main.maxTilesX - 45 - plan.Width), Math.Max(42, y - plan.Anchor.Y), plan.Width, plan.Height);

	private static bool Free(IslandPlan plan, Rectangle area) {
		if (!GenVars.structures.CanPlace(area, 2)) return false;
		for (int x = 0; x < plan.Width; x++)
			for (int y = 0; y < plan.Height; y++)
				if (Main.tile[area.X + x, area.Y + y] is { HasTile: true } tile && !Cloud(tile)) return false;
		return true;
	}

	// Scraps of the game's clouds are not worth losing a place over.
	private static bool Cloud(Tile tile) => tile.TileType is TileID.Cloud or TileID.RainCloud or TileID.SnowCloud;

	private static void Raise(IslandPlan plan, Rectangle area, IslandLoot loot, IslandTheme theme) {
		for (int x = area.Left; x < area.Right; x++)
			for (int y = area.Top; y < area.Bottom; y++)
				if (Main.tile[x, y].HasTile && Cloud(Main.tile[x, y])) Main.tile[x, y].ClearTile();
		IslandPainter.Paint(plan, area.X, area.Y, (x, y, _) => loot.Place(x, y));
		GenVars.structures.AddProtectedStructure(area, 4);
		SkyIslandRegistry.Add(new Point(area.X + plan.Anchor.X, area.Y + plan.Anchor.Y), theme);
	}
}

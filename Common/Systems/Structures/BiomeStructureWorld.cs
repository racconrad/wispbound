using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Structures;

// Small furnished buildings in every biome of a new world, beside the dungeon and around the jungle temple.
public class BiomeStructureWorld : ModSystem
{
	// Tiles kept between two of these, and between the forest house and the spawn point.
	private const int Apart = 90, FromSpawn = 200;
	private readonly List<Rectangle> built = new();

	public override void PostWorldGen() {
		if (!WorldFeatures.BiomeStructures) return;
		built.Clear();
		int surface = (int)Main.worldSurface, rock = (int)Main.rockLayer, hell = Main.UnderworldLayer;
		Rectangle under = new(100, surface + 20, Main.maxTilesX - 200, hell - surface - 60);
		var sites = new (string Name, StructureStyle Style, Rectangle[] Search)[] {
			("forest", StructureStyle.Forest, new[] { new Rectangle(300, 50, Main.maxTilesX - 600, surface - 50) }),
			("cavern", StructureStyle.Cavern, new[] { new Rectangle(100, rock, under.Width, hell - rock - 60) }),
			("snow", StructureStyle.Snow, new[] { under }),
			("desert", StructureStyle.Desert, new[] { under }),
			("jungle", StructureStyle.Jungle, new[] { under }),
			("mushroom", StructureStyle.Mushroom, new[] { under }),
			WorldGen.crimson ? ("crimson", StructureStyle.Crimson, new[] { under }) : ("corruption", StructureStyle.Corruption, new[] { under }),
			("ocean", StructureStyle.Ocean, new[] { new Rectangle(60, 50, 320, surface + 60), new Rectangle(Main.maxTilesX - 380, 50, 320, surface + 60) }),
			("underworld", StructureStyle.Underworld, new[] { new Rectangle(100, hell + 20, under.Width, Main.maxTilesY - hell - 60) }),
			// Shrines in the jungle around the temple, and crypts in the rock beside the dungeon.
			("temple shrine", StructureStyle.Temple, new[] { Around(GenVars.tLeft, GenVars.tTop, GenVars.tRight, GenVars.tBottom, 160) }),
			("dungeon crypt", Crypt(), new[] { Around(Main.dungeonX, surface + 40, Main.dungeonX, rock + 100, 160) }),
		};

		// Every kind appears at least once, hive nests included; the rest of the world's share lands at random.
		int[] wanted = new int[sites.Length + 1];
		Array.Fill(wanted, 1);
		for (int extra = WorldScale.Roll((12, 13), (14, 16), (17, 20)) - wanted.Length; extra > 0; extra--)
			// The first is the forest one, the only kind in plain sight: there is never a second.
			wanted[WorldGen.genRand.Next(1, wanted.Length)]++;

		for (int n = 0; n < sites.Length; n++)
			Scatter(sites[n].Name, sites[n].Style, wanted[n], sites[n].Search);

		int hives = 0;
		for (int attempt = 0; hives < wanted[^1] && attempt < 60000; attempt++)
			if (HiveNest.TryBuild(under)) hives++;
		Mod.Logger.Info($"Structures, hive nests: {hives}/{wanted[^1]}");
	}

	private static Rectangle Around(int left, int top, int right, int bottom, int margin) =>
		Rectangle.Intersect(new Rectangle(left - margin, top - margin, right - left + margin * 2, bottom - top + margin * 2),
			new Rectangle(60, 60, Main.maxTilesX - 120, Main.maxTilesY - 120));

	// The crypt takes the colour of this world's dungeon. Its walls are the placed kind, so no guardian comes for it.
	private static StructureStyle Crypt() {
		ushort brick = TileID.BlueDungeonBrick;
		ushort wall = WallID.BlueDungeon;
		for (int y = Main.dungeonY - 5; y < Main.dungeonY + 30; y++) {
			if (!WorldGen.InWorld(Main.dungeonX, y, 10) || !Main.tile[Main.dungeonX, y].HasTile) continue;
			ushort type = Main.tile[Main.dungeonX, y].TileType;
			if (type == TileID.GreenDungeonBrick) (brick, wall) = (type, WallID.GreenDungeon);
			else if (type == TileID.PinkDungeonBrick) (brick, wall) = (type, WallID.PinkDungeon);
		}
		return StructureStyle.Crypt with { Block = brick, Wall = wall };
	}

	// Sites with two searches, the oceans, take turns between them.
	private void Scatter(string name, StructureStyle style, int wanted, Rectangle[] searches) {
		int made = 0, first = WorldGen.genRand.Next(searches.Length);
		for (int attempt = 0; attempt < 60000 && made < wanted; attempt++) {
			Rectangle search = searches[(first + made) % searches.Length];
			if (search.Width <= 0 || search.Height <= 0) break;
			int x = WorldGen.genRand.Next(search.Left, search.Right), y = WorldGen.genRand.Next(search.Top, search.Bottom);
			if (!WorldGen.InWorld(x, y, 40) || !Ground(style, x, y) || Main.tile[x, y - 1].HasTile && Main.tileSolid[Main.tile[x, y - 1].TileType] && attempt < 20000) continue;
			string[] plan = style.Layout();
			Rectangle area = StructureBuilder.Area(plan, x, y);
			if (!StructureBuilder.Free(area, style.Ground) || Crowded(area, attempt)) continue;
			if (style == StructureStyle.Forest && Math.Abs(x - Main.spawnTileX) < FromSpawn) continue;
			StructureBuilder.Build(plan, style, area);
			built.Add(area);
			made++;
		}
		Mod.Logger.Info($"Structures, {name}: {made}/{wanted}");
	}

	// Spacing is given up late in the search, so a cramped world still gets one of each kind.
	private bool Crowded(Rectangle area, int attempt) {
		if (attempt > 40000) return false;
		area.Inflate(Apart, Apart);
		return built.Exists(other => other.Intersects(area));
	}

	private static bool Ground(StructureStyle style, int x, int y) =>
		Main.tile[x, y].HasTile && Array.IndexOf(style.Ground, Main.tile[x, y].TileType) >= 0;
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Replaces the winding temple of a new world with a far larger random labyrinth.</summary>
public class TempleAnnex : ModSystem
{
	private TempleMaze maze;
	private TempleStrays strays;

	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		int altar = tasks.FindIndex(t => t.Name.Equals("Lihzahrd Altars"));
		if (altar < 0)
			return;
		maze = null;
		tasks.Insert(altar + 1, new PassLegacy("Wispbound Temple Labyrinth", Generate));
		tasks.Add(new PassLegacy("Wispbound Temple Finish", Finish));
	}

	private void Generate(GenerationProgress progress, GameConfiguration configuration) {
		progress.Message = Language.GetTextValue("Mods.Wispbound.WorldGen.TempleLabyrinth");
		Rectangle temple = Bounds();
		if (temple.Width == 0)
			return;
		maze = TempleMaze.Around(temple);
		strays = new TempleStrays(maze.Area);
		maze.Build();
		Rectangle area = maze.Area;
		GenVars.structures.AddProtectedStructure(area, 4);
		(GenVars.tLeft, GenVars.tTop, GenVars.tRight, GenVars.tBottom) = (area.Left, area.Top, area.Right, area.Bottom);
	}

	// Traps and growth go last: later passes strip mechanisms.
	private void Finish(GenerationProgress progress, GameConfiguration configuration) {
		if (maze == null)
			return;
		TempleMargin.Clear(maze);
		TempleFacade.Raise(maze);
		TempleTraps.Arm(maze);
		TempleDecor.Dress(maze);
		strays.Settle(maze.Area);
		WorldGen.RangeFrame(maze.Area.X, maze.Area.Y, maze.Area.Right, maze.Area.Bottom);
	}

	private static Rectangle Bounds() {
		int left = Main.maxTilesX, top = Main.maxTilesY, right = 0, bottom = 0;
		for (int x = 10; x < Main.maxTilesX - 10; x++)
			for (int y = (int)Main.worldSurface; y < Main.UnderworldLayer; y++)
				if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.LihzahrdBrick) {
					left = System.Math.Min(left, x);
					top = System.Math.Min(top, y);
					right = System.Math.Max(right, x + 1);
					bottom = System.Math.Max(bottom, y + 1);
				}
		return right == 0 ? Rectangle.Empty : new Rectangle(left, top, right - left, bottom - top);
	}
}

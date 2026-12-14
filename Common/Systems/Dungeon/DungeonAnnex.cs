using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Scatters the extra rooms along the dungeon while a new world is generated.</summary>
public class DungeonAnnex : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		int dungeon = tasks.FindIndex(t => t.Name.Equals("Dungeon"));
		if (dungeon < 0)
			return;
		tasks.Insert(dungeon + 1, new PassLegacy("Wispbound Dungeon Annex", Generate));
		tasks.Add(new PassLegacy("Wispbound Dungeon Annex Finish", Finish));
	}

	private void Generate(GenerationProgress progress, GameConfiguration configuration) {
		progress.Message = Language.GetTextValue("Mods.Wispbound.WorldGen.DungeonAnnex");
		AnnexBrush brush = AnnexBrush.ForThisWorld();
		new DungeonRooms(brush, Mod).Place(BiomeVaults.Plans());
	}

	// Traps and tidying go last: later passes strip mechanisms and scatter altars over any floor.
	private static void Finish(GenerationProgress progress, GameConfiguration configuration) {
		AnnexBrush brush = AnnexBrush.ForThisWorld();
		foreach ((RoomKind kind, Rectangle area) in StructureRooms.All) {
			if (!StructureRooms.InDungeon(kind))
				continue;
			for (int x = area.X; x < area.Right; x++) {
				for (int y = area.Y; y < area.Bottom; y++) {
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType is TileID.DemonAltar or TileID.SmallPiles or TileID.LargePiles
						or TileID.LargePiles2 or TileID.JungleThorns)
						tile.ClearTile();
				}
			}
			if (kind == RoomKind.Traps)
				AnnexRooms.ArmTraps(brush, area);
			if (kind <= RoomKind.Treasury)
				DungeonTraps.Arm(brush, area);
			DungeonDecor.Dress(brush, area);
			WorldGen.RangeFrame(area.X - 2, area.Y - 2, area.Right + 2, area.Bottom + 2);
		}
	}
}

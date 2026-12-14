using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Jungle chests the temple grows over move to the caves just outside it, with everything they held.</summary>
internal sealed class TempleStrays
{
	private readonly record struct Stray(ushort Type, int Style, Point At, Item[] Loot);

	private readonly List<Stray> strays = [];

	/// <summary>Remembers every chest in the way; the old temple's own are left to be replaced.</summary>
	public TempleStrays(Rectangle area) {
		foreach (Chest chest in Main.chest) {
			if (chest == null || !area.Contains(chest.x, chest.y))
				continue;
			Tile tile = Main.tile[chest.x, chest.y];
			int style = tile.TileFrameX / 36;
			if (tile.HasTile && Main.tileContainer[tile.TileType]
				&& !(tile.TileType == TileID.Containers && style == Structures.StructureChest.Lihzahrd))
				strays.Add(new Stray(tile.TileType, style, new Point(chest.x, chest.y), chest.item));
		}
	}

	public void Settle(Rectangle area) {
		foreach (Stray stray in strays) {
			Tile tile = Main.tile[stray.At.X, stray.At.Y];
			if (tile.HasTile && Main.tileContainer[tile.TileType])
				continue;
			Place(stray, area);
		}
	}

	// Widening rings around where it stood, always outside the temple.
	private static void Place(Stray stray, Rectangle area) {
		for (int reach = 1; reach < 500; reach++)
			for (int step = -reach; step <= reach; step++)
				foreach (Point offset in new[] { new Point(step, -reach), new Point(step, reach), new Point(-reach, step), new Point(reach, step) }) {
					int x = stray.At.X + offset.X, y = stray.At.Y + offset.Y;
					if (area.Contains(x, y) || !WorldGen.InWorld(x, y, 40) || y < Main.worldSurface || !Room(x, y))
						continue;
					int index = WorldGen.PlaceChest(x, y + 1, stray.Type, false, stray.Style);
					if (index < 0)
						continue;
					for (int i = 0; i < Math.Min(stray.Loot.Length, Main.chest[index].item.Length); i++)
						Main.chest[index].item[i] = stray.Loot[i];
					return;
				}
	}

	// Two dry open columns on solid ground.
	private static bool Room(int x, int y) {
		for (int column = x; column < x + 2; column++) {
			for (int row = y; row < y + 2; row++)
				if (Main.tile[column, row].HasTile || Main.tile[column, row].LiquidAmount > 0)
					return false;
			if (!WorldGen.SolidTile(column, y + 2))
				return false;
		}
		return true;
	}
}

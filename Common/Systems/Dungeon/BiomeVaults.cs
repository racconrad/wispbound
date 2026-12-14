using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Takes the dungeon's biome chests from where the game left them and gives each a hidden room of its own.</summary>
internal static class BiomeVaults
{
	private const int Width = 26, Height = 16;

	/// <summary>One plan per biome chest found. The original is only removed once its room exists.</summary>
	public static List<DungeonRooms.Plan> Plans() {
		var plans = new List<DungeonRooms.Plan>();
		for (int i = 0; i < Main.maxChests; i++) {
			if (Main.chest[i] is not { } chest)
				continue;
			Tile tile = Main.tile[chest.x, chest.y];
			if (!tile.HasTile || Kind(tile) is not { } kind)
				continue;
			int index = i, x = chest.x, y = chest.y, style = tile.TileFrameX / 36;
			ushort type = tile.TileType;
			Item[] loot = chest.item;
			plans.Add(new DungeonRooms.Plan(kind, Width, Height,
				(brush, room) => BiomeVaultLooks.Dress(brush, room, kind, type, style, loot), true,
				() => Remove(index, x, y)));
		}
		return plans;
	}

	private static RoomKind? Kind(Tile tile) {
		int style = tile.TileFrameX / 36;
		if (tile.TileType == TileID.Containers2)
			return style == 13 ? RoomKind.DesertVault : null;
		if (tile.TileType != TileID.Containers)
			return null;
		return style switch {
			23 => RoomKind.JungleVault,
			24 or 25 => RoomKind.EvilVault,
			26 => RoomKind.HallowVault,
			27 => RoomKind.FrozenVault,
			_ => null,
		};
	}

	private static void Remove(int index, int left, int top) {
		for (int x = left; x < left + 2; x++)
			for (int y = top; y < top + 2; y++) {
				Tile tile = Main.tile[x, y];
				tile.ClearTile();
			}
		Main.chest[index] = null;
	}
}

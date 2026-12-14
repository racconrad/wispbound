using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Cave;

// Shared touches that turn a built hall into an abandoned ruin: crumbled stonework, holes in the back walls,
// cobwebs in the corners, a few lamps still burning among broken ones, and the odd chest left behind.
internal static class RuinDecor
{
	// Knocks out the given block types in small clusters, as if pieces of the structure had fallen.
	public static void Crumble(Rectangle area, int oneIn, params ushort[] types) {
		for (int i = area.Left; i < area.Right; i++)
			for (int j = area.Top; j < area.Bottom; j++) {
				if (!WorldGen.genRand.NextBool(oneIn) || !Is(i, j, types)) continue;
				int r = WorldGen.genRand.Next(1, 3);
				for (int dx = -r; dx <= r; dx++)
					for (int dy = -r; dy <= r; dy++)
						if (dx * dx + dy * dy <= r * r && Is(i + dx, j + dy, types) && WorldGen.genRand.NextBool(3, 4)) {
							Tile tile = Main.tile[i + dx, j + dy];
							tile.HasTile = false;
						}
			}
	}

	// Torn patches of the background wall, so the cave rock shows through.
	public static void WallHoles(Rectangle area, int count) {
		for (int n = 0; n < count; n++) {
			int cx = WorldGen.genRand.Next(area.Left, area.Right), cy = WorldGen.genRand.Next(area.Top, area.Bottom);
			int rx = WorldGen.genRand.Next(3, 8), ry = WorldGen.genRand.Next(2, 6);
			for (int dx = -rx; dx <= rx; dx++)
				for (int dy = -ry; dy <= ry; dy++) {
					float d = dx * dx / (float)(rx * rx) + dy * dy / (float)(ry * ry);
					if (d > 1f || d > 0.6f && WorldGen.genRand.NextBool(2) || !WorldGen.InWorld(cx + dx, cy + dy, 10)) continue;
					Tile wall = Main.tile[cx + dx, cy + dy];
					wall.WallType = WallID.None;
				}
		}
	}

	// Cobwebs in every upper corner of the open space, thicker the more enclosed the corner is.
	public static void Cobwebs(Rectangle area, int oneIn) {
		for (int i = area.Left + 1; i < area.Right - 1; i++)
			for (int j = area.Top + 1; j < area.Bottom - 1; j++) {
				if (Main.tile[i, j].HasTile || Main.tile[i, j].LiquidAmount > 0) continue;
				bool roof = Main.tile[i, j - 1].HasTile, side = Main.tile[i - 1, j].HasTile || Main.tile[i + 1, j].HasTile;
				if (roof && side && WorldGen.genRand.NextBool(2) || roof && WorldGen.genRand.NextBool(oneIn))
					WorldGen.PlaceTile(i, j, TileID.Cobweb, true);
			}
	}

	// Lamps and candles left standing on free floor spots: the ruin's only light besides its glowing stones.
	public static void Lamps(Rectangle area, int count, params int[] items) {
		for (int n = 0, tries = 0; n < count && tries < count * 40; tries++) {
			int x = WorldGen.genRand.Next(area.Left + 2, area.Right - 2), y = WorldGen.genRand.Next(area.Top + 2, area.Bottom - 2);
			if (Main.tile[x, y].HasTile || !Main.tile[x, y + 1].HasTile || !Main.tileSolid[Main.tile[x, y + 1].TileType] && !Main.tileSolidTop[Main.tile[x, y + 1].TileType]) continue;
			Item item = ContentSamples.ItemsByType[items[WorldGen.genRand.Next(items.Length)]];
			if (!WorldGen.PlaceObject(x, y, item.createTile, true, item.placeStyle)) continue;
			n++;
		}
	}

	// Up to count chests of the given kind with the depth's ordinary loot, each placed only with the given chance.
	public static void Chests(Rectangle area, int count, int chance, int chestItem) {
		int style = ContentSamples.ItemsByType[chestItem].placeStyle;
		for (int n = 0; n < count; n++) {
			if (WorldGen.genRand.Next(100) >= chance) continue;
			for (int tries = 0; tries < 60; tries++) {
				int x = WorldGen.genRand.Next(area.Left + 4, area.Right - 4), y = WorldGen.genRand.Next(area.Top + 4, area.Bottom - 4);
				if (Main.tile[x, y].HasTile) continue;
				if (WorldGen.AddBuriedChest(x, y, 0, false, style, false, TileID.Containers)) break;
			}
		}
	}

	private static bool Is(int x, int y, ushort[] types) {
		if (!WorldGen.InWorld(x, y, 10) || !Main.tile[x, y].HasTile) return false;
		ushort type = Main.tile[x, y].TileType;
		return Array.IndexOf(types, type) >= 0;
	}
}

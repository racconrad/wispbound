using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.Enums;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Cave;

// The marble sanctum: a pillared hall dug into a marble cave, the Last Innocent's arena, so the fight needs no
// search for a good spot. Made with the world, or once in an older world the first time it is loaded.
public class MarbleSanctum : ModSystem
{
	public const int Width = 150, Height = 64, Shell = 4;
	public static Rectangle Bounds;
	private static bool tried;

	public static bool Contains(Player player) => Bounds.Width > 0 && Bounds.Contains(player.Center.ToTileCoordinates());

	public override void ClearWorld() {
		Bounds = Rectangle.Empty;
		tried = false;
	}

	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		if (!WorldFeatures.MarbleRuins) return;
		int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
		tasks.Insert(index < 0 ? tasks.Count : index, new PassLegacy("Wispbound Marble Sanctum", (_, _) => TryBuild()));
	}

	public override void PostUpdateWorld() {
		if (tried || Bounds.Width > 0 || Main.netMode == NetmodeID.MultiplayerClient) return;
		tried = true;
		if (TryBuild() && Main.netMode == NetmodeID.Server)
			NetMessage.SendTileSquare(-1, Bounds.X, Bounds.Y, Bounds.Width, Bounds.Height);
	}

	// A marble-rich spot whose ground is only natural blocks, so nothing anyone built is ever dug away.
	private static bool TryBuild() {
		int top = (int)Main.rockLayer, bottom = Main.UnderworldLayer - Height - 40;
		if (bottom <= top) return false;
		for (int attempt = 0; attempt < 4000; attempt++) {
			int x = WorldGen.genRand.Next(60, Main.maxTilesX - Width - 60), y = WorldGen.genRand.Next(top, bottom);
			if (!CaveDecor.Has(x + Width / 2, y + Height / 2, TileID.Marble)) continue;
			Rectangle area = new(x, y, Width, Height);
			if (AbyssArena.Bounds.Width > 0 && area.Intersects(AbyssArena.Bounds) || !Natural(area)) continue;
			Build(area);
			Bounds = area;
			if (WorldGen.gen) GenVars.structures.AddProtectedStructure(area, 12);
			return true;
		}
		return false;
	}

	private static bool Natural(Rectangle area) {
		if (WorldGen.gen && !GenVars.structures.CanPlace(area, 12)) return false;
		int marble = 0;
		for (int i = area.Left; i < area.Right; i++)
			for (int j = area.Top; j < area.Bottom; j++) {
				Tile tile = Main.tile[i, j];
				if (Main.wallDungeon[tile.WallType] || Main.wallHouse[tile.WallType] || tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Lava) return false;
				if (!tile.HasTile) continue;
				// Loose natural decor (pots, statues, stalactites) is dug away; containers, altars, dungeon and temple stop it.
				if (Main.tileContainer[tile.TileType] || Main.tileDungeon[tile.TileType] ||
					tile.TileType is TileID.LihzahrdBrick or TileID.Platforms or TileID.DemonAltar) return false;
				if (tile.TileType == TileID.Marble) marble++;
			}
		return marble > area.Width * area.Height / 10;
	}

	// A ruined temple hall half swallowed by the cave: its ceiling sags and both ends have caved in, so the hall is not
	// a box but an uneven gallery. Inside, the stonework has crumbled, the back walls are torn, cobwebs fill the corners,
	// fallen drums and marble lie on the floor, a few lamps still burn, and a chest or two may have been left behind.
	private static void Build(Rectangle area) {
		int left = area.Left + Shell, right = area.Right - Shell, floor = area.Bottom - Shell - 1;
		int[] top = new int[area.Width];
		int sag = 0;
		for (int i = left; i < right; i++) {
			sag = Math.Clamp(sag + WorldGen.genRand.Next(-1, 2), 0, 8);
			int edge = Math.Min(i - left, right - 1 - i);
			// The two ends have caved in: the ceiling comes down to meet rubble slopes.
			int cave = edge < 16 ? (16 - edge) * 2 + WorldGen.genRand.Next(3) : 0;
			top[i - area.Left] = Math.Min(floor - 4, area.Top + Shell + 2 + sag + cave);
		}
		for (int i = left; i < right; i++) {
			int ceiling = top[i - area.Left];
			for (int j = ceiling - 3; j <= floor + 3; j++) {
				Tile tile = Main.tile[i, j];
				bool inside = j >= ceiling && j <= floor;
				if (inside) {
					tile.ClearEverything();
					tile.WallType = WallID.MarbleUnsafe;
				}
				else if (!tile.HasTile || !Main.tileSolid[tile.TileType]) {
					// A thin shell of the cave's marble keeps the hall closed without a straight border.
					tile.ClearEverything();
					tile.HasTile = true;
					tile.TileType = TileID.Marble;
				}
			}
			Main.tile[i, floor + 1].TileType = TileID.MarbleBlock;
			// The broken entablature under the sagging ceiling.
			if (!WorldGen.genRand.NextBool(5) && top[i - area.Left] < floor - 12)
				for (int j = top[i - area.Left]; j < top[i - area.Left] + 2; j++) {
					Tile beam = Main.tile[i, j];
					beam.HasTile = true;
					beam.TileType = TileID.MarbleBlock;
				}
		}
		int mid = area.Left + Width / 2;
		for (int i = mid - 40; i <= mid + 40; i++)
			for (int j = top[i - area.Left] + 2; j <= floor; j++)
				Main.tile[i, j].WallType = WallID.MarbleBlock;
		for (int i = area.Left + 20; i < area.Right - 20; i += 14)
			for (int j = top[i - area.Left] + 2; j <= floor; j++) {
				Main.tile[i, j].WallType = WallID.Marble;
				Main.tile[i + 1, j].WallType = WallID.Marble;
			}
		// Rubble slopes where the ends caved in.
		for (int i = left; i < right; i++) {
			int edge = Math.Min(i - left, right - 1 - i);
			if (edge >= 14) continue;
			int pile = (14 - edge) + WorldGen.genRand.Next(-1, 2);
			for (int k = 0; k < pile; k++) {
				Tile tile = Main.tile[i, floor - k];
				tile.HasTile = true;
				tile.TileType = WorldGen.genRand.NextBool(4) ? TileID.MarbleBlock : TileID.Marble;
			}
		}
		// Broken columns: standing near the ends, snapped at different heights.
		foreach (int i in new[] { left + 16, left + 17, right - 17, right - 18, mid - 42, mid + 42 })
			for (int j = floor, height = WorldGen.genRand.Next(8, Math.Max(9, floor - top[i - area.Left])); j > floor - height; j--) {
				Tile column = Main.tile[i, j];
				column.HasTile = true;
				column.TileType = TileID.MarbleColumn;
			}
		int platform = ContentSamples.ItemsByType[ItemID.MarblePlatform].placeStyle;
		for (int tier = 1; tier <= 3; tier++) {
			int j = floor - tier * 12;
			for (int i = left + 20; i < right - 20; i++)
				if ((i - area.Left) % 30 < 22 && top[i - area.Left] < j - 3 && !WorldGen.genRand.NextBool(9))
					WorldGen.PlaceTile(i, j, TileID.Platforms, true, true, -1, platform);
		}
		ushort rubble = (ushort)ModContent.TileType<Content.Tiles.Cave.MarbleRubbleTile>(), relic = (ushort)ModContent.TileType<Content.Tiles.Cave.MarbleRelicTile>();
		for (int i = left + 18; i < right - 24; i += WorldGen.genRand.Next(8, 14)) {
			int roll = WorldGen.genRand.Next(4);
			if (roll == 0) {
				int tall = WorldGen.genRand.Next(2, 5);
				for (int j = 0; j < tall; j++) {
					Tile drum = Main.tile[i, floor - j];
					drum.HasTile = true;
					drum.TileType = TileID.MarbleColumn;
				}
			}
			else if (roll == 3) {
				// A fallen slab lying across the floor.
				for (int dx = 0; dx < WorldGen.genRand.Next(3, 6); dx++) {
					Tile slab = Main.tile[i + dx, floor];
					slab.HasTile = true;
					slab.TileType = TileID.MarbleBlock;
					if (dx == 0) slab.Slope = SlopeType.SlopeDownRight;
				}
			}
			else CaveDecor.Furnishing(i, floor, 6, roll == 1 ? 4 : 6, TileID.MarbleBlock, roll == 1 ? rubble : relic, WorldGen.genRand.Next(3));
		}
		Rectangle hall = new(left, area.Top, right - left, floor - area.Top + 1);
		RuinDecor.Crumble(hall, 90, TileID.MarbleBlock, TileID.MarbleColumn);
		RuinDecor.WallHoles(hall, 14);
		// Only two of the chandeliers still hang; the rest of the light is candles and lamps on the floor and ledges.
		Item chandelier = ContentSamples.ItemsByType[ItemID.MarbleChandelier];
		foreach (int i in new[] { mid - 30, mid + 30 })
			WorldGen.PlaceObject(i, top[i - area.Left] + 2, chandelier.createTile, true, chandelier.placeStyle);
		RuinDecor.Lamps(hall, 10, ItemID.MarbleLamp, ItemID.MarbleCandle, ItemID.MarbleCandelabra);
		int[] statues = { ItemID.AngelStatue, ItemID.ArmorStatue, ItemID.SpearStatue, ItemID.ShieldStatue };
		for (int tier = 1; tier <= 3; tier++) {
			Item statue = ContentSamples.ItemsByType[statues[tier % statues.Length]];
			WorldGen.PlaceObject(left + 32 + tier * 28, floor - tier * 12 - 1, statue.createTile, true, statue.placeStyle);
		}
		RuinDecor.Cobwebs(hall, 14);
		RuinDecor.Chests(hall, 2, 55, ItemID.MarbleChest);
		WorldGen.RangeFrame(area.Left, area.Top, area.Right, area.Bottom);
	}

	public override void SaveWorldData(TagCompound tag) {
		if (Bounds.Width == 0) return;
		tag["sanctum"] = new[] { Bounds.X, Bounds.Y, Bounds.Width, Bounds.Height };
	}

	public override void LoadWorldData(TagCompound tag) {
		int[] b = tag.ContainsKey("sanctum") ? tag.GetIntArray("sanctum") : null;
		Bounds = b is { Length: 4 } ? new Rectangle(b[0], b[1], b[2], b[3]) : Rectangle.Empty;
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write(Bounds.X); writer.Write(Bounds.Y); writer.Write(Bounds.Width); writer.Write(Bounds.Height);
	}

	public override void NetReceive(BinaryReader reader) =>
		Bounds = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
}

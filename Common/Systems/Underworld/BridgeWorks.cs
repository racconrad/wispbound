using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Underworld;

/// <summary>Builds a found span: two brick towers on solid ground, a sagging deck between them, rails, chains, lanterns and lamps.</summary>
internal static class BridgeWorks
{
	public static void Build(BridgeSpan s) {
		var rand = WorldGen.genRand;
		Tower(s, s.First);
		Tower(s, s.Last - BridgeSpan.Tower + 1);
		int gapAt = -100, gapLength = rand.Next(1, 4);
		if (s.Deck >= 24 && rand.NextBool()) gapAt = rand.Next(s.Deck / 3, s.Deck * 2 / 3);
		int platform = Sample(ItemID.ObsidianPlatform).placeStyle, fence = Sample(ItemID.WroughtIronFence).createWall;
		for (int i = 0; i < s.Deck; i++) {
			int x = s.First + BridgeSpan.Tower + i, y = s.DeckRow(i);
			if (i >= gapAt && i < gapAt + gapLength) {
				Debris(x, y);
				continue;
			}
			WorldGen.PlaceTile(x, y, TileID.Platforms, true, true, -1, platform);
			Wall(x, y - 1, fence);
			Wall(x, y - 2, fence);
		}
		Lamps(s, gapAt, gapLength);
		WorldGen.RangeFrame(s.First - 1, s.Row - BridgeSpan.Clearance - 1, s.Last + 1, s.Bottom + 1);
	}

	// A tower fills three columns from the shore down to solid ground, with a lintel over the walkway that carries a lantern.
	private static void Tower(BridgeSpan s, int left) {
		for (int c = left; c < left + BridgeSpan.Tower; c++) {
			int bottom = s.Pillar(c);
			for (int y = s.Row; y <= bottom; y++) Brick(c, y, y == s.Row ? TileID.HellstoneBrick : TileID.ObsidianBrick);
			Brick(c, s.Row - BridgeSpan.Clearance, TileID.ObsidianBrick);
		}
		int post = Sample(ItemID.ObsidianBrickWall).createWall, mid = left + 1;
		foreach (int c in new[] { left, left + 2 }) {
			for (int y = s.Row - BridgeSpan.Clearance + 1; y < s.Row; y++) Wall(c, y, post);
			for (int y = s.Row - BridgeSpan.Clearance + 1; y <= s.Row - BridgeSpan.Clearance + 3; y++) Chain(c, y);
		}
		Item lantern = Sample(ItemID.ObsidianLantern);
		WorldGen.PlaceObject(mid, s.Row - BridgeSpan.Clearance + 1, lantern.createTile, true, lantern.placeStyle);
	}

	// One lamp every so often along the deck, not beside a gap.
	private static void Lamps(BridgeSpan s, int gapAt, int gapLength) {
		Item lamp = Sample(ItemID.ObsidianLamp);
		for (int i = 6; i < s.Deck - 3; i += 14) {
			if (i >= gapAt - 1 && i <= gapAt + gapLength) continue;
			WorldGen.PlaceObject(s.First + BridgeSpan.Tower + i, s.DeckRow(i) - 1, lamp.createTile, true, lamp.placeStyle);
		}
	}

	// Planks that fell out of a gap lie on whatever ground is below, if any.
	private static void Debris(int x, int y) {
		for (int j = y + 1; j < y + 14; j++) {
			if (!BridgeSpan.Solid(x, j)) continue;
			if (!BridgeSpan.Solid(x, j - 1) && WorldGen.genRand.NextBool(2)) Brick(x, j - 1, TileID.ObsidianBrick);
			return;
		}
	}

	private static Item Sample(int type) => ContentSamples.ItemsByType[type];

	private static void Brick(int x, int y, int type) {
		if (BridgeSpan.Solid(x, y)) return;
		Main.tile[x, y].LiquidAmount = 0;
		WorldGen.PlaceTile(x, y, type, true, true);
	}

	private static void Chain(int x, int y) {
		if (BridgeSpan.Solid(x, y)) return;
		Tile tile = Main.tile[x, y];
		tile.HasTile = true;
		tile.TileType = TileID.Chain;
	}

	private static void Wall(int x, int y, int wall) {
		if (WorldGen.InWorld(x, y, 5) && Main.tile[x, y].WallType == WallID.None) Main.tile[x, y].WallType = (ushort)wall;
	}
}

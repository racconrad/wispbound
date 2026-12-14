using Terraria.ID;

namespace Wispbound.Common.Systems.Structures;

internal sealed partial record StructureStyle
{
	// A hut under piled snow, with icicles off its eaves.
	public static readonly StructureStyle Snow = new(TileID.BorealWood, WallID.BorealWood, ItemID.BorealWoodPlatform, ItemID.FrozenChest,
		ItemID.BorealWoodCandle, new int[] { ItemID.BorealWoodWorkBench, ItemID.BorealWoodTable }, new ushort[] { TileID.SnowBlock, TileID.IceBlock }) {
		Accent = TileID.SnowBlock, Accent2 = TileID.IceBlock, Column = TileID.BorealBeam, Pots = 4, Banner = ItemID.BlueBanner,
		Hanging = ItemID.BorealWoodLantern,
		Plan = new[] {
			"        AAAA        ",
			"      AAAAAAAA      ",
			"    AA########AA    ",
			"  AA##....H...##AA  ",
			" aa#............#aa ",
			" T #............# T ",
			"   ..............   ",
			"   .P....C...F.L.   ",
			" AA##############AA ",
		},
	};

	// A flat sandstone house on columns, with jars and fossils.
	public static readonly StructureStyle Desert = new(TileID.SandstoneBrick, WallID.SandstoneBrick, ItemID.PalmWoodPlatform, ItemID.DesertChest,
		ItemID.Candle, new int[] { ItemID.Keg, ItemID.WorkBench }, new ushort[] { TileID.Sandstone, TileID.HardenedSand }) {
		Accent = TileID.DesertFossil, Column = TileID.SandstoneColumn, Pots = 34, Banner = ItemID.YellowBanner,
		Plan = new[] {
			"  # # # #### # # #  ",
			"  ################  ",
			"  #A....H..H....A#  ",
			"  #..............#  ",
			"  .I....====....I.  ",
			"  .I............I.  ",
			"  .I............I.  ",
			"  .I.P...C...P.LI.  ",
			" AA##############AA ",
		},
	};

	// A reef house with coral on a sand bed.
	public static readonly StructureStyle Ocean = new(TileID.ReefBlock, WallID.ReefWall, ItemID.PalmWoodPlatform, ItemID.WaterChest,
		ItemID.Candle, new int[] { ItemID.Keg }, new ushort[] { TileID.Sand }) {
		Accent = TileID.Sand, Plant = TileID.Coral, Hanging = ItemID.PalmWoodLantern,
		Plan = new[] {
			"       ######       ",
			"     ##########     ",
			"    #.....H....#    ",
			"    #..........#    ",
			"    ............    ",
			"    ............    ",
			" ss ..P..C..L... ss ",
			" AAA############AAA ",
		},
	};

	// An obsidian keep with banners and candelabra.
	public static readonly StructureStyle Underworld = new(TileID.ObsidianBrick, WallID.ObsidianBrick, ItemID.ObsidianPlatform, ItemID.ObsidianChest,
		ItemID.ObsidianCandelabra, new int[] { ItemID.ObsidianWorkBench, ItemID.ObsidianTable }, new ushort[] { TileID.Ash }) {
		Pots = 13, Banner = ItemID.HellboundBanner, Hanging = ItemID.ObsidianLantern,
		Plan = new[] {
			"  ## ## #### ## ##  ",
			"  ################  ",
			"  #B....H..H....B#  ",
			"  #..............#  ",
			"  #....======....#  ",
			"  ................  ",
			"  ................  ",
			"  .L...F..C..P..L.  ",
			"####################",
		},
	};
}

using Terraria.ID;

namespace Wispbound.Common.Systems.Structures;

internal sealed partial record StructureStyle
{
	// A broken altar: snapped spires, chains, bones and thorns.
	public static readonly StructureStyle Corruption = new(TileID.EbonstoneBrick, WallID.EbonstoneBrick, ItemID.EbonwoodPlatform, ItemID.EbonwoodChest,
		ItemID.EbonwoodCandle, new int[] { ItemID.EbonwoodWorkBench, ItemID.EbonwoodTable }, new ushort[] { TileID.Ebonstone }) {
		Plant = TileID.CorruptThorns, Pots = 16, Hanging = ItemID.EbonwoodLantern,
		Plan = new[] {
			"  #    #    #    #  ",
			"  ##  ###  ###  ##  ",
			"  ################  ",
			"  #KB..........BK#  ",
			"  #K............K#  ",
			"  ................  ",
			"  .......C..L.....  ",
			"ss.O....####...O..ss",
			"####################",
		},
	};

	public static readonly StructureStyle Crimson = Corruption with {
		Block = TileID.CrimtaneBrick, Wall = WallID.CrimtaneBrick, Platform = ItemID.ShadewoodPlatform, Chest = ItemID.ShadewoodChest,
		Lamp = ItemID.ShadewoodCandle, Furniture = new int[] { ItemID.ShadewoodWorkBench, ItemID.ShadewoodTable },
		Ground = new ushort[] { TileID.Crimstone }, Plant = TileID.CrimsonThorns, Pots = 22, Hanging = ItemID.ShadewoodLantern,
	};

	// A stepped lihzahrd shrine.
	public static readonly StructureStyle Temple = new(TileID.LihzahrdBrick, WallID.LihzahrdBrickUnsafe, ItemID.RichMahoganyPlatform, ItemID.LihzahrdChest,
		ItemID.LihzahrdCandle, new int[] { ItemID.LihzahrdWorkBench, ItemID.LihzahrdTable }, new ushort[] { TileID.JungleGrass, TileID.Mud }) {
		Pots = 28, Hanging = ItemID.LihzahrdLantern,
		Plan = new[] {
			"      ########      ",
			"    ############    ",
			"  ################  ",
			"  ##.H........H.##  ",
			"  #..............#  ",
			"  ................  ",
			"  .......C........  ",
			"  .P....####....P.  ",
			"  ################  ",
		},
	};

	// Columns holding a pale roof over a cloud.
	public static readonly StructureStyle Sky = new(TileID.Sunplate, WallID.DiscWall, ItemID.SkywarePlatform, ItemID.SkywareChest,
		ItemID.SkywareCandle, new int[] { ItemID.SkywareWorkbench, ItemID.SkywareTable }, new ushort[] { TileID.Cloud }) {
		Column = TileID.MarbleColumn, Hanging = ItemID.SkywareLantern,
		Plan = new[] {
			"        ####        ",
			"     ##########     ",
			"   ##############   ",
			"   I....H..H....I   ",
			"   I............I   ",
			"   I............I   ",
			"   I.L...C....F.I   ",
			"  ################  ",
		},
	};

	// Takes the brick and wall of this world's dungeon.
	public static readonly StructureStyle Crypt = new(TileID.BlueDungeonBrick, WallID.BlueDungeon, ItemID.WoodPlatform, ItemID.GoldChest,
		ItemID.Candle, new int[] { ItemID.Bookcase }, new ushort[] { TileID.Stone, TileID.Dirt }) {
		Pots = 10, Banner = ItemID.MarchingBonesBanner,
		Plan = new[] {
			"  ################  ",
			"  #WK..B.B.....KW#  ",
			"  #K............K#  ",
			"  #..............#  ",
			"  ................  ",
			"  ................  ",
			"  ..F...C...F..O..  ",
			"  ################  ",
		},
	};
}

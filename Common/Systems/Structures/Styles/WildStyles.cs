using Terraria.ID;

namespace Wispbound.Common.Systems.Structures;

internal sealed partial record StructureStyle
{
	// A cabin grown over with leaves.
	public static readonly StructureStyle Forest = new(TileID.GrayBrick, WallID.Wood, ItemID.WoodPlatform, ItemID.Chest,
		ItemID.Candle, new int[] { ItemID.WorkBench, ItemID.Keg }, new ushort[] { TileID.Grass, TileID.Dirt }) {
		Accent = TileID.LeafBlock, Accent2 = TileID.Grass,
		Plan = new[] {
			"      AAAAAAAA      ",
			"    AA########AA    ",
			"  AA##...HH...##AA  ",
			" AA#............#AA ",
			" V #....====....# V ",
			" V #............# V ",
			"   ..............   ",
			" s .P...L..F..C.. s ",
			" aa##############aa ",
		},
	};

	// An abandoned mining post.
	public static readonly StructureStyle Cavern = new(TileID.WoodBlock, WallID.Planked, ItemID.WoodPlatform, ItemID.GoldChest,
		ItemID.Candle, new int[] { ItemID.Keg, ItemID.Sawmill }, new ushort[] { TileID.Stone }) {
		Plan = new[] {
			"  ##################  ",
			"  #W....H....H....W#  ",
			"  #................#  ",
			"  I....====..====..I  ",
			"  I................I  ",
			"  ..................  ",
			"  ..................  ",
			"RR..P...C....F..L...RR",
			"######################",
		},
	};

	// An open pavilion under the growth.
	public static readonly StructureStyle Jungle = new(TileID.RichMahogany, WallID.RichMaogany, ItemID.RichMahoganyPlatform, ItemID.IvyChest,
		ItemID.RichMahoganyCandle, new int[] { ItemID.RichMahoganyWorkBench, ItemID.RichMahoganyTable }, new ushort[] { TileID.JungleGrass, TileID.Mud }) {
		Accent = TileID.JungleGrass, Column = TileID.RichMahoganyBeam, Vine = TileID.JungleVines, Plant = TileID.JunglePlants, Pots = 7,
		Plan = new[] {
			"      AAAAAAAA      ",
			"   AAAA######AAAA   ",
			"  AAAAAAAAAAAAAAAA  ",
			"  VV.I...HH...I.VV  ",
			"  V..I........I..V  ",
			"  V..I..====..I..V  ",
			"  ...I........I...  ",
			"  .S.I.C....F.I.S.  ",
			" AAAAA########AAAAA ",
		},
	};

	// A mushroom cap with a room under it.
	public static readonly StructureStyle Mushroom = new(TileID.MushroomBlock, WallID.Mushroom, ItemID.MushroomPlatform, ItemID.MushroomChest,
		ItemID.MushroomCandle, new int[] { ItemID.MushroomWorkBench, ItemID.MushroomTable }, new ushort[] { TileID.MushroomGrass }) {
		Accent = TileID.MushroomGrass, Column = TileID.MushroomBeam, Vine = TileID.MushroomVines, Plant = TileID.MushroomPlants,
		Hanging = ItemID.MushroomLantern,
		Plan = new[] {
			"       ######       ",
			"    ############    ",
			"  AA############AA  ",
			"  VV#...H..H...#VV  ",
			"  V #..........# V  ",
			"    #..........#    ",
			"    ............    ",
			" ss ..C....F.L.. ss ",
			" AAA############AAA ",
		},
	};
}

using Terraria.ID;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Secrets;

internal static class SecretStyles
{
	private static StructureStyle Make(ushort block, ushort wall, int statue) =>
		new(block, wall, ItemID.WoodPlatform, ItemID.Chest, ItemID.Candle, [statue], []);

	// Pale stone, moonlit glass and blue gems.
	public static StructureStyle Well => Make(TileID.PearlstoneBrick, WallID.PearlstoneBrick, ItemID.AngelStatue) with {
		Accent = TileID.SapphireGemspark, Accent2 = TileID.DiamondGemspark, Column = TileID.MarbleColumn,
		Glass = WallID.BlueStainedGlass, Torch = 1, Banner = ItemID.BlueBanner,
	};

	// Obsidian, red glass and embers.
	public static StructureStyle Gate => Make(TileID.ObsidianBrick, WallID.ObsidianBrick, ItemID.ImpStatue) with {
		Accent = TileID.RubyGemspark, Column = TileID.GraniteColumn, Glass = WallID.RedStainedGlass, Torch = 2,
		Banner = ItemID.RedBanner,
	};

	public static StructureStyle Falls => Make(TileID.GrayBrick, WallID.GrayBrick, ItemID.AngelStatue) with {
		Accent = TileID.SapphireGemspark, Column = TileID.MarbleColumn, Torch = 1,
		Banner = ItemID.BlueBanner,
	};
}

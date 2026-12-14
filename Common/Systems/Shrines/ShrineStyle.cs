using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Shrines;

/// <summary>What a shrine is made of, taken from the biome it hides in.</summary>
internal sealed record ShrineStyle(ushort Block, ushort Floor, ushort Accent, ushort Wall, int Statue)
{
	// The arch behind the weapon, the curtains falling at both sides, the torches and the pots.
	public ushort Niche { get; init; } = WallID.GrayBrick;
	public ushort Fall { get; init; } = WallID.Waterfall;
	public int Torch { get; init; } = ItemID.Torch;
	public int Pots { get; init; }

	public static ShrineStyle Cavern => new(TileID.Stone, TileID.GreenMoss, TileID.Dirt, WallID.RocksUnsafe1, ItemID.SwordStatue) { Pots = 0 };
	public static ShrineStyle Roots => new(TileID.LivingWood, TileID.Grass, TileID.LeafBlock, WallID.LivingWoodUnsafe, ItemID.StarStatue)
		{ Niche = WallID.LivingLeaf };
	public static ShrineStyle Shimmer => new(TileID.Stone, TileID.VioletMoss, TileID.Amethyst, WallID.RocksUnsafe1, ItemID.StarStatue)
		{ Niche = WallID.PearlstoneBrick, Torch = ItemID.PurpleTorch };
	public static ShrineStyle Jungle => new(TileID.Mud, TileID.JungleGrass, TileID.LivingMahogany, WallID.JungleUnsafe, ItemID.AngelStatue)
		{ Niche = WallID.RichMaogany, Torch = ItemID.JungleTorch, Pots = 7 };
	public static ShrineStyle Desert => new(TileID.Sandstone, TileID.HardenedSand, TileID.DesertFossil, WallID.Sandstone, ItemID.BowStatue)
		{ Niche = WallID.SandstoneBrick, Fall = (ushort)ContentSamples.ItemsByType[ItemID.SandFallWall].createWall, Torch = ItemID.DesertTorch, Pots = 34 };
}

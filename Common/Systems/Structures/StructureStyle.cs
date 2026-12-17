using System.Linq;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Structures;

// One biome's building: its materials, its own floor plan and what dresses it. Ground is what the site must be made of.
//
// Plan legend. ' ' left as it was, '.' room with back wall, '#' block, '=' platform, 'A'/'a' accent blocks,
// 'I' column, 'C' chest, 'L' lamp, 'F' furniture, 'P' pot, 'H' hanging lantern, 'B' banner, 'K' chain,
// 'W' cobweb, 'T' icicle or drip, 'O' bones, 'V' vine, 'S' plant indoors, 's' plant outdoors, 'R' rail,
// ',' open air, '~' water, 'h' half block, 'g' glass wall, 'Y' torch.
internal sealed partial record StructureStyle(ushort Block, ushort Wall, int Platform, int Chest, int Lamp, int[] Furniture, ushort[] Ground)
{
	public string[] Plan { get; init; }
	public ushort Accent { get; init; }
	public ushort Accent2 { get; init; }
	public ushort Column { get; init; } = TileID.WoodenBeam;
	public ushort Vine { get; init; } = TileID.Vines;
	public ushort Plant { get; init; } = TileID.Plants;
	public int Pots { get; init; }
	public ushort Glass { get; init; }
	public int Torch { get; init; }
	public int Banner { get; init; } = ItemID.RedBanner;
	public int Hanging { get; init; } = ItemID.ChainLantern;

	// Half of the buildings face the other way.
	public string[] Layout() => WorldGen.genRand.NextBool() ? Plan : Plan.Select(row => new string(row.Reverse().ToArray())).ToArray();
}

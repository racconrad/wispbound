using Microsoft.Xna.Framework;
using Terraria.GameContent.Biomes;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Shrines;

/// <summary>The game's Enchanted Sword shrine gives way to the four relic shrines.</summary>
public class NoSwordShrine : ModSystem
{
	public override void Load() => On_EnchantedSwordBiome.Place += Skip;

	// Reported as placed, so the generator does not keep trying.
	private static bool Skip(On_EnchantedSwordBiome.orig_Place orig, EnchantedSwordBiome self, Point origin, StructureMap structures) => true;
}

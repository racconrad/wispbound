using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Common.Cutscenes;

// The four celestial pillars, in the order the scenes number them.
internal static class Pillars
{
	public static readonly (int Npc, int Fragment, Color Color)[] All = {
		(NPCID.LunarTowerSolar, ItemID.FragmentSolar, new Color(255, 150, 50)),
		(NPCID.LunarTowerVortex, ItemID.FragmentVortex, new Color(60, 230, 180)),
		(NPCID.LunarTowerNebula, ItemID.FragmentNebula, new Color(245, 110, 220)),
		(NPCID.LunarTowerStardust, ItemID.FragmentStardust, new Color(80, 170, 255)),
	};
}

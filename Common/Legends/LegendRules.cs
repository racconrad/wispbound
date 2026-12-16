using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Config;

namespace Wispbound.Common.Legends;

// The game's weapons given a whole new trick, and the light each one carries.
internal static class LegendRules
{
	public static Color? Light(int type) => type switch {
		ItemID.EnchantedSword => new Color(120, 220, 255),
		ItemID.Starfury => new Color(255, 120, 210),
		ItemID.BladeofGrass => new Color(130, 230, 90),
		ItemID.FieryGreatsword => new Color(255, 140, 40),
		ItemID.NightsEdge => new Color(180, 90, 240),
		ItemID.Boomstick => new Color(255, 180, 60),
		ItemID.Minishark => new Color(255, 80, 60),
		ItemID.BeesKnees => new Color(255, 200, 50),
		ItemID.PhoenixBlaster => new Color(255, 110, 40),
		ItemID.WaterBolt => new Color(70, 150, 255),
		ItemID.DemonScythe => new Color(160, 80, 255),
		ItemID.SpaceGun => new Color(90, 255, 110),
		_ => null,
	};

	public static bool Is(int type) => WispboundWorldConfig.Now.WeaponReworks && Light(type) != null;
}

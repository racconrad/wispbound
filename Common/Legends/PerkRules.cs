using Terraria.ID;
using Wispbound.Common.Config;

namespace Wispbound.Common.Legends;

// More of the game's weapons given a signature touch (Minishark, Night's Edge and the rest of the first twelve live in LegendRules).
internal static class PerkRules
{
	public static bool Has(int type) => type is ItemID.Muramasa or ItemID.Megashark or ItemID.BeeGun or ItemID.FlowerofFire
		or ItemID.FlowerofFrost or ItemID.MagicMissile or ItemID.Vilethorn or ItemID.CrystalStorm or ItemID.GoldenShower
		or ItemID.NimbusRod or ItemID.RainbowRod or ItemID.BubbleGun;

	// Muramasa is a plain swing; the others ride on what they fire.
	public static bool Shoots(int type) => type != ItemID.Muramasa && Has(type);

	public static bool Is(int type) => WispboundWorldConfig.Now.WeaponReworks && Has(type);
}

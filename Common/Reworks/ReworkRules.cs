using Terraria;
using Terraria.ID;
using Wispbound.Common.Config;

namespace Wispbound.Common.Reworks;

// The weapons given a second life: the game's weak ones, and what blood moon enemies drop.
internal static class ReworkRules
{
	private static bool Weak(int type) => type is ItemID.Harpoon or ItemID.ChainKnife or ItemID.Anchor or ItemID.KOCannon
		or ItemID.AquaScepter or ItemID.Sandgun or ItemID.RedRyder or ItemID.SnowballCannon or ItemID.PaperAirplaneA
		or ItemID.PaperAirplaneB or ItemID.ZombieArm or ItemID.BreathingReed or ItemID.ProximityMineLauncher or ItemID.NorthPole;

	private static bool Blood(int type) => type is ItemID.BloodRainBow or ItemID.VampireFrogStaff or ItemID.DripplerFlail
		or ItemID.SharpTears or ItemID.SanguineStaff or ItemID.Bananarang;

	public static bool IsShortsword(Item item) => item.ModItem == null && item.useStyle == ItemUseStyleID.Rapier && item.damage > 0;

	public static bool Reworked(Item item) => Weak(item.type) || Blood(item.type) || IsShortsword(item);

	// The host's switch for that half.
	public static bool On(int type) => Blood(type) ? WispboundWorldConfig.Now.BloodWeapons : WispboundWorldConfig.Now.WeaponReworks;

	// What the weak ones needed besides a new trick. Blood moon weapons take theirs on the item (BloodMoonWeapons).
	public static float Damage(Item item) => item.type switch {
		ItemID.PaperAirplaneA or ItemID.PaperAirplaneB => 3f,
		ItemID.BreathingReed => 2f,
		ItemID.Harpoon or ItemID.ChainKnife or ItemID.RedRyder => 1.6f,
		ItemID.ZombieArm or ItemID.AquaScepter => 1.35f,
		ItemID.Sandgun or ItemID.SnowballCannon => 1.25f,
		ItemID.Anchor or ItemID.KOCannon or ItemID.ProximityMineLauncher or ItemID.NorthPole => 1.15f,
		_ => IsShortsword(item) ? 1.3f : 1f,
	};
}

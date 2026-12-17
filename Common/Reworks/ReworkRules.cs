using Terraria;
using Terraria.ID;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;
using Wispbound.Common.Gems;
using Wispbound.Content.Items.Weapons.Ocean;

namespace Wispbound.Common.Reworks;

// The weapons given a second life: the game's weak ones, and what blood moon enemies drop.
internal static class ReworkRules
{
	private static bool Weak(int type) => type is ItemID.Harpoon or ItemID.ChainKnife or ItemID.Anchor or ItemID.KOCannon
		or ItemID.AquaScepter or ItemID.Sandgun or ItemID.RedRyder or ItemID.SnowballCannon or ItemID.PaperAirplaneA
		or ItemID.PaperAirplaneB or ItemID.ZombieArm or ItemID.BreathingReed or ItemID.ProximityMineLauncher or ItemID.NorthPole
		or ItemID.EnchantedBoomerang or ItemID.IceBoomerang or ItemID.Flamarang or ItemID.Blowpipe or ItemID.SpaceGun
		or ItemID.FlintlockPistol or ItemID.WandofSparking;

	private static bool Blood(int type) => type is ItemID.BloodRainBow or ItemID.VampireFrogStaff or ItemID.DripplerFlail
		or ItemID.SharpTears or ItemID.SanguineStaff or ItemID.Bananarang;

	public static bool IsShortsword(Item item) => ArsenalRules.Covered(item) && item.useStyle == ItemUseStyleID.Rapier && item.damage > 0;

	// The vanilla weapon whose rework an item follows: itself, or for this mod's, the one it is built like.
	public static int Twin(Item item) => item.ModItem switch {
		TetheredHarpoon => ItemID.Harpoon,
		AnchorFlail => ItemID.KOCannon,
		_ => item.type,
	};

	public static bool Reworked(Item item) => Weak(Twin(item)) || Blood(item.type) || IsShortsword(item) || GemTraits.StaffOf(item.type) >= 0;

	// The host's switch for that half.
	public static bool On(int type) => Blood(type) ? WispboundWorldConfig.Now.BloodWeapons : WispboundWorldConfig.Now.WeaponReworks;

	// What the weak ones needed besides a new trick. Blood moon weapons take theirs on the item (BloodMoonWeapons).
	public static float Damage(Item item) => item.type switch {
		ItemID.PaperAirplaneA or ItemID.PaperAirplaneB => 3f,
		ItemID.BreathingReed => 2f,
		ItemID.Blowpipe => 1.6f,
		ItemID.FlintlockPistol or ItemID.WandofSparking => 1.4f,
		ItemID.EnchantedBoomerang or ItemID.IceBoomerang or ItemID.SpaceGun => 1.2f,
		ItemID.Flamarang => 1.15f,
		ItemID.Harpoon or ItemID.ChainKnife or ItemID.RedRyder => 1.6f,
		ItemID.ZombieArm or ItemID.AquaScepter => 1.35f,
		ItemID.Sandgun or ItemID.SnowballCannon => 1.25f,
		ItemID.Anchor or ItemID.KOCannon or ItemID.ProximityMineLauncher or ItemID.NorthPole => 1.15f,
		// Gem staffs were the weakest staffs of their tier.
		_ when GemTraits.StaffOf(item.type) >= 0 => 1.25f,
		// The mod's own needle is already tuned to its tier.
		_ => item.ModItem == null && IsShortsword(item) ? 1.3f : 1f,
	};
}

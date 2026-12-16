using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;

namespace Wispbound.Common.Swords;

// Swords that are swung by hand, the game's and this mod's. Shortswords stab and yoyos fly, so neither counts.
internal static class SwordRules
{
	public const float Finisher = 0.5f, PerStreak = 0.05f;
	public const int MaxStreak = 4;
	// Extra damage of a fully charged cut, and how long cuts and finisher take against a plain swing.
	public const float Heavy = 1.5f, CutTime = 0.85f, FinisherTime = 1.4f;

	public static bool IsSword(Item item) =>
		ArsenalRules.Covered(item) && item.damage > 0 && item.maxStack == 1 && !item.consumable && item.ammo == 0
		&& item.useStyle == ItemUseStyleID.Swing && !item.noMelee && !item.noUseGraphic
		&& item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.CountsAsClass(DamageClass.Melee);
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Swords;

// The game's swords that are swung by hand. Shortswords stab and yoyos fly, so neither counts.
internal static class SwordRules
{
	public const float Finisher = 0.5f, PerStreak = 0.05f;
	public const int MaxStreak = 4;

	public static bool IsSword(Item item) =>
		item.ModItem == null && item.damage > 0 && item.maxStack == 1 && !item.consumable && item.ammo == 0
		&& item.useStyle == ItemUseStyleID.Swing && !item.noMelee && !item.noUseGraphic
		&& item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.CountsAsClass(DamageClass.Melee);
}

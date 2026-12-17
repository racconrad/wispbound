using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;

namespace Wispbound.Common.Swords;

// Swords that are swung by hand, the game's and this mod's. Shortswords stab and yoyos fly, so neither counts.
internal static class SwordRules
{
	public const float Finisher = 0.5f, PerStreak = 0.05f;
	public const int MaxStreak = 4;
	// Extra damage of a fully charged cut, and how long cuts and finisher take against a plain swing.
	public const float Heavy = 1.5f, CutTime = 0.85f, FinisherTime = 1.4f;

	// Their blade is the arc they throw, so the item itself hits nothing.
	public static bool Arc(Item item) => item.type is ItemID.NightsEdge or ItemID.Excalibur or ItemID.TrueNightsEdge
		or ItemID.TrueExcalibur or ItemID.TerraBlade;

	public static bool IsSword(Item item) =>
		ArsenalRules.Covered(item) && item.damage > 0 && item.maxStack == 1 && !item.consumable && item.ammo == 0
		&& item.useStyle == ItemUseStyleID.Swing && (!item.noMelee || Arc(item) && WispboundWorldConfig.Now.ArcSwords) && !item.noUseGraphic
		&& item.pick == 0 && item.axe == 0 && item.hammer == 0 && item.CountsAsClass(DamageClass.Melee);
}

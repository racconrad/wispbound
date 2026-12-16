using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Reworks;

namespace Wispbound.Common.Reworks;

/// <summary>The parts of a rework that live on the weapon itself. All of it happens by just using it.</summary>
public class ReworkItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && ReworkRules.Reworked(entity);

	public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage) {
		if (ReworkRules.On(item.type)) damage *= ReworkRules.Damage(item);
	}

	// Paper planes leave the hand as a flight of three.
	public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (item.type is ItemID.PaperAirplaneA or ItemID.PaperAirplaneB && ReworkRules.On(item.type))
			for (int i = -1; i <= 1; i += 2)
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.18f), type, damage, knockback, player.whoAmI);
		return true;
	}

	// The two that hit with the item and not with a projectile.
	public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (!ReworkRules.On(item.type)) return;
		if (item.type == ItemID.ZombieArm && player.GetModPlayer<ReworkPlayer>().Every(item.type, 3))
			ReworkEffect.Spawn(player, player.GetSource_ItemUse(item), EffectKind.Zone, EffectTone.Grave, target.Bottom, Vector2.Zero, item.damage, item.DamageType);
		if (item.type == ItemID.BreathingReed && !target.boss) target.AddBuff(ModContent.BuffType<BubbledBuff>(), 100);
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (!ReworkRules.On(item.type)) return;
		string key = ReworkRules.IsShortsword(item) ? "Shortsword"
			// The mod's anchor shares the punching cannon's wave but not its words.
			: item.ModItem?.Name == "AnchorFlail" ? "AnchorFlail" : ItemID.Search.GetName(ReworkRules.Twin(item));
		tooltips.Add(new TooltipLine(Mod, "Rework", Language.GetTextValue("Mods.Wispbound.Reworks." + key)));
	}
}

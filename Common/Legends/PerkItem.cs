using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Legends;

// The tooltip of each touch, and the one that lives on a swing.
public class PerkItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
		lateInstantiation && entity.ModItem == null && PerkRules.Has(entity.type);

	// Every fifth blow of Muramasa is answered by a blue echo of the blade on the enemy.
	public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone) {
		if (item.type != ItemID.Muramasa || player.whoAmI != Main.myPlayer || !PerkRules.Is(item.type)
			|| player.GetModPlayer<LegendPlayer>().Tally(item.type) % 5 != 0) return;
		PerkEffect.Spawn(player.GetSource_ItemUse(item), player, PerkEffect.Kind.Burst, target.Center, Vector2.Zero,
			player.GetWeaponDamage(item) * 2 / 5, item.DamageType, PerkEffect.Echo);
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (PerkRules.Is(item.type))
			tooltips.Add(new TooltipLine(Mod, "Legend", Language.GetTextValue("Mods.Wispbound.Legends." + ItemID.Search.GetName(item.type))));
	}
}

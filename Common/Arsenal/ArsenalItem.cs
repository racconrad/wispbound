using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Weapons;

namespace Wispbound.Common.Arsenal;

public class ArsenalItem : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && ArsenalRules.Kind(entity) != ArmKind.None;

	// Holding fire through a reload or a cooldown simply resumes when it ends.
	public override bool CanUseItem(Item item, Player player) =>
		player.whoAmI != Main.myPlayer || player.GetModPlayer<ArsenalPlayer>().CanFire(item);

	// A cast that follows a hit costs nothing.
	public override void ModifyManaCost(Item item, Player player, ref float reduce, ref float mult) {
		if (player.GetModPlayer<ArsenalPlayer>().Rhythm > 0 && ArsenalRules.Live(item) == ArmKind.Caster) mult = 0f;
	}

	public override void ModifyShootStats(Item item, Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) {
		ArmKind kind = ArsenalRules.Live(item);
		if (kind != ArmKind.None) ArsenalTricks.Shoot(item, player, kind, ref velocity, ref damage, ref knockback);
	}

	// The tome's page-flip: a second, weaker copy of the cast leaves at a slight angle.
	public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		if (!arms.Echo) return true;
		Projectile.NewProjectile(source, player.MountedCenter, velocity.RotatedBy(0.14f * player.direction), type, (int)(damage * ArsenalRules.Echo), knockback, player.whoAmI);
		if (arms.Gear.Cuffs) arms.Refund();
		if (!Main.dedServ) MagicCast.PageFlip(player, velocity);
		return true;
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		ArmKind kind = ArsenalRules.Live(item);
		if (kind != ArmKind.None) tooltips.Add(new TooltipLine(Mod, "Arsenal", Language.GetTextValue("Mods.Wispbound.Arsenal." + kind)));
	}
}

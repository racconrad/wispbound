using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Content.Projectiles.Storm;

namespace Wispbound.Common.Minions;

// Each staff says what its order does, with the holder's own numbers.
public class OrderTooltip : GlobalItem
{
	// These two send out something other than what their staff shoots.
	private static int Minion(Item item) => item.type == ItemID.StormTigerStaff ? ProjectileID.StormTigerTier1
		: item.shoot == ModContent.ProjectileType<RaijuCharge>() ? ModContent.ProjectileType<RaijuMinion>() : item.shoot;

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (!WispboundWorldConfig.Now.MinionOrders || item.damage <= 0 || !OrderTricks.Table.TryGetValue(Minion(item), out Trick trick)) return;
		tooltips.Add(new TooltipLine(Mod, "Order", Language.GetTextValue("Mods.Wispbound.Orders.Tooltip", CommandPlayer.Bound,
			trick.Count, OrderRules.ShotDamage(Main.LocalPlayer.GetWeaponDamage(item), trick.Count), OrderRules.Wait / 60)));
	}
}

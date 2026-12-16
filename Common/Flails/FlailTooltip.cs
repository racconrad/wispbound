using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Flails;

public class FlailTooltip : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && FlailRules.IsFlail(entity.shoot);

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (WispboundWorldConfig.Now.Maces) tooltips.Add(new TooltipLine(Mod, "FlailSpin", Language.GetTextValue("Mods.Wispbound.Flails.Spin")));
	}
}

using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;

namespace Wispbound.Common.Yoyos;

public class YoyoTooltip : GlobalItem
{
	public override bool AppliesToEntity(Item entity, bool lateInstantiation) => ItemID.Sets.Yoyo[entity.type] && ArsenalRules.Covered(entity);

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
		if (WispboundWorldConfig.Now.YoyoGuard) tooltips.Add(new TooltipLine(Mod, "YoyoGuard", Language.GetTextValue("Mods.Wispbound.Yoyos.Guard")));
	}
}

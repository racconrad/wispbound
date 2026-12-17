using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Items.Crystals;

namespace Wispbound.Common.Resonance
{
	// Every Wispbound accessory and gear piece: icon line always, full guide and element combos with Shift.
	public class ResonanceGuideGlobalItem : GlobalItem
	{
		public override bool AppliesToEntity(Item entity, bool lateInstantiation) => lateInstantiation && entity.ModItem?.Mod is Wispbound && entity.accessory;

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			GearItem gear = item.ModItem as GearItem;
			string key = "Mods.Wispbound.Guide." + (gear != null ? gear.Id.ToString() : item.ModItem.Name);
			if (!Language.Exists(key)) return;
			Mark element = gear != null ? GearInfo.ElementOf(gear.Id) : item.ModItem.Name == "VoidFocus" ? Mark.Void : Mark.None;
			string icon = element != Mark.None ? ResonanceGuide.Tag(element) : ResonanceGuide.Tag(ReactionId.ResonantSurge);
			Color color = element != Mark.None ? Resonance.ColorFor(element) : Color.White;
			string[] rows = Language.GetTextValue(key).Split('\n');
			tooltips.Add(ResonanceGuide.Line(Mod, "GuideShort", $"{icon} {rows[0]}", color));
			if (!ResonanceKeys.Guide.Current) {
				tooltips.Add(ResonanceGuide.Line(Mod, "GuideHint", Language.GetTextValue("Mods.Wispbound.Guide.ShiftPrompt", ResonanceKeys.Bound), Color.Gray));
				return;
			}
			for (int i = 1; i < rows.Length; i++)
				tooltips.Add(ResonanceGuide.Line(Mod, "Guide" + i, rows[i], Color.LightGray));
			if (element != Mark.None)
				tooltips.Add(ResonanceGuide.Line(Mod, "GuideElement", ResonanceGuide.MarkLine(element), color));
		}
	}
}

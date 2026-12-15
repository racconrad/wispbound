using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance.Ui;
using Wispbound.Content.Buffs.Tonics;

namespace Wispbound.Common.Resonance
{
	public class ResonanceGlobalItem : GlobalItem
	{
		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			Mark mark = ShownMark(item);
			if (mark == Mark.None)
				return;

			string line = ResonanceGuide.MarkLine(mark);
			if (item.buffType <= 0 && item.ammo == 0) line += " (" + GearInfo.Roman(MarkResolver.TierOf(item)) + ")";
			var lines = new List<TooltipLine> {
				ResonanceGuide.Line(Mod, "ResonanceMark", line, Resonance.ColorFor(mark))
			};
			if (item.buffType > 0)
				lines.Add(ResonanceGuide.Line(Mod, "ResonanceTonic", ResonanceGuide.Text("TonicNote"), Color.LightGray));

			int damageIndex = tooltips.FindIndex(t => t.Mod == "Terraria" && t.Name == "Damage");
			tooltips.InsertRange(damageIndex >= 0 ? damageIndex + 1 : tooltips.Count, lines);
		}

		// Cached because the inventory pip asks every frame.
		private static readonly Dictionary<int, Mark> TonicMarks = new();

		internal static Mark ShownMark(Item item) {
			// Nothing is shown before the Guide explains it.
			if (!Main.LocalPlayer.TryGetModPlayer(out GearGiftPlayer gift) || !gift.received) return Mark.None;
			if (item.buffType > 0 && BuffLoader.GetBuff(item.buffType) is ElementalTonicBuff tonic) {
				if (!TonicMarks.TryGetValue(item.buffType, out Mark cached))
					TonicMarks[item.buffType] = cached = Enum.TryParse(tonic.Name.Replace("TonicBuff", ""), out Mark m) ? m : Mark.None;
				return cached;
			}
			if (item.ammo == 0 && !MarkResolver.IsEligible(item)) return Mark.None;
			return MarkResolver.ResolveItem(item);
		}
	}
}

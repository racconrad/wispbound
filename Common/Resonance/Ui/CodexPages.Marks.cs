using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.Resonance.Ui
{
	internal static partial class CodexPages
	{
		private static readonly List<Item>[] Sources = new List<Item>[(int)Mark.Void + 1];

		private static void BuildMarks() {
			for (Mark m = Mark.Haunt; m <= Mark.Void; m++) {
				Sources[(int)m] = new List<Item>();
				Rows.Add(new Row(ResonanceGuide.MarkName(m), ResonanceGuide.Text("MarkEffect." + m), Resonance.ColorFor(m), 76));
			}
			for (int type = ItemID.Count; type < ItemLoader.ItemCount; type++) {
				if (!ContentSamples.ItemsByType.TryGetValue(type, out Item item) || item.ModItem?.Mod is not Wispbound) continue;
				Mark mark = ResonanceGlobalItem.ShownMark(item);
				if (mark != Mark.None) Sources[(int)mark].Add(item);
			}
		}

		private static void DrawMarks(SpriteBatch sb, Rectangle area) {
			float y = area.Y + 24;
			for (int k = 0; k < Rows.Count; k++) {
				Row row = Rows[k];
				List<Item> items = Sources[k + 1];
				ResonanceIcons.Draw(sb, ResonanceIcons.Of((Mark)(k + 1)), new Vector2(area.X + 24, y + 30), 32f, Color.White);
				float x = area.X + 52, width = area.Right - x - 4;
				ResonanceIcons.Text(sb, row.Title, new Vector2(x, y), row.Color, 0.85f);
				ResonanceIcons.Text(sb, row.Body, new Vector2(x + 90, y + 1), Color.White, ResonanceIcons.Fit(row.Body, width - 90, 0.75f));

				// Two rows of item icons; cells shrink once a mark has too many sources to fit at full size.
				int perRow = Math.Max((int)(width / 26f), (items.Count + 1) / 2);
				float cell = Math.Min(26f, width / perRow);
				for (int i = 0; i < items.Count; i++) {
					Rectangle slot = new((int)(x + i % perRow * cell), (int)(y + 20 + i / perRow * 26), (int)cell, 26);
					ItemSlot.DrawItemIcon(items[i], ItemSlot.Context.ChatItem, sb, slot.Center.ToVector2(), 1f, cell - 2f, Color.White);
					if (CodexSystem.Hover(slot)) Main.instance.MouseText(items[i].Name, items[i].rare);
				}
				y += row.Height;
			}
		}
	}
}

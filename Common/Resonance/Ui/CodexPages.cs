using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Resonance.Ui
{
	// Rows are built when a tab opens (so language changes apply) and only drawn afterwards.
	internal static partial class CodexPages
	{
		public const int Tabs = 3;
		private static readonly string[] TabKeys = { "Marks", "Pairs", "Classes" };
		private static readonly string[] TabNames = new string[Tabs];

		private record Row(string Title, string Body, Color Color, int Height, Mark[] Marks = null, ReactionId Id = ReactionId.None);

		private static readonly List<Row> Rows = new();
		private static string header;
		private static int page;

		public static string Title { get; private set; }

		public static string TabName(int i) => TabNames[i];

		public static void Build(int tab) {
			page = tab;
			Title = ResonanceGuide.Text("Codex.Title");
			for (int i = 0; i < Tabs; i++) TabNames[i] = ResonanceGuide.Text("Codex.Tab." + TabKeys[i]);
			header = ResonanceGuide.Text("Codex.How." + TabKeys[tab]);
			Rows.Clear();
			if (tab == 0) BuildMarks();
			else if (tab == 2) BuildClasses();
			else BuildReactions();
		}

		private static void BuildReactions() {
			Span<Mark> marks = stackalloc Mark[2];
			for (ReactionId id = ReactionId.BloomSpirit; id < ReactionId.ResonantSurge; id++) {
				Mark[] needed = marks[..ReactionCatalog.Ingredients(id, marks)].ToArray();
				string names = string.Join(" + ", Array.ConvertAll(needed, ResonanceGuide.MarkName));
				Rows.Add(new Row($"{ResonanceGuide.ReactionName(id)}  ({names})", ResonanceGuide.Effect(id),
					ReactionCatalog.ColorFor(id), 36, needed, id));
			}
			Rows.Add(new Row(ResonanceGuide.ReactionName(ReactionId.ResonantSurge),
				ResonanceGuide.Effect(ReactionId.ResonantSurge), Color.White, 36, null, ReactionId.ResonantSurge));
		}

		private static void BuildClasses() {
			for (HitClass cls = HitClass.Melee; cls <= HitClass.Summon; cls++) {
				ClassFinisher finisher = ResonanceGuide.FinisherFor(cls);
				string title = ResonanceGuide.Format("Codex.ClassTitle", ResonanceGuide.Text("Codex.Class." + cls),
					ResonanceGuide.Text($"Finisher.{finisher}.Name"));
				Rows.Add(new Row(title, ResonanceGuide.Text($"Finisher.{finisher}.Effect") + "\n" + ResonanceGuide.Text("Codex.Swap." + cls),
					Color.Orange, 60));
			}
			Rows.Add(new Row(ResonanceGuide.Text("ConcordTag"), ResonanceGuide.Text("ConcordEffect"), Color.Gold, 40));
			Rows.Add(new Row(ResonanceGuide.Text("Codex.RulesTitle"), ResonanceGuide.Text("Codex.Rules"), Color.LightSkyBlue, 76));
		}

		public static void Draw(SpriteBatch sb, Rectangle area) {
			ResonanceIcons.Text(sb, header, new Vector2(area.X + 4, area.Y), Color.LightGray, ResonanceIcons.Fit(header, area.Width - 8, 0.8f));
			if (page == 0) {
				DrawMarks(sb, area);
				return;
			}
			float y = area.Y + 24;
			foreach (Row row in Rows) {
				float x = area.X + 4;
				if (row.Id != ReactionId.None) {
					for (int i = 0; row.Marks != null && i < row.Marks.Length; i++)
						ResonanceIcons.Draw(sb, ResonanceIcons.Of(row.Marks[i]), new Vector2(x + 12 + i * 27, y + 17), 24f, Color.White);
					ResonanceIcons.Draw(sb, ResonanceIcons.Of(row.Id), new Vector2(x + 92, y + 17), 32f, Color.White);
					x += 116;
				}
				float width = area.Right - x - 4;
				ResonanceIcons.Text(sb, row.Title, new Vector2(x, y), row.Color, ResonanceIcons.Fit(row.Title, width, 0.8f));
				ResonanceIcons.Text(sb, row.Body, new Vector2(x, y + 18), Color.White, ResonanceIcons.Fit(row.Body, width, 0.75f));
				y += row.Height;
			}
		}
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Resonance
{
	// Builds tooltip and codex text straight from ReactionCatalog, so the guide never drifts from the rules.
	public static class ResonanceGuide
	{
		private const string Key = "Mods.Wispbound.Resonance.";

		public static string Text(string key) => Language.GetTextValue(Key + key);
		public static string Format(string key, params object[] args) => Language.GetTextValue(Key + key, args);
		public static string MarkName(Mark m) => Text("MarkName." + m);
		public static string ReactionName(ReactionId id) => Text("Reaction." + id);
		public static string Effect(ReactionId id) => Text("Discover." + id);
		public static string Tag(Mark m) => $"[wbr:{m}]";
		public static string Tag(ReactionId id) => $"[wbr:{id}]";

		public static string MarkLine(Mark m) => $"{Tag(m)} {Format("Tooltip", MarkName(m), Text("MarkEffect." + m))}";

		public static ClassFinisher FinisherFor(HitClass cls) => cls switch {
			HitClass.Melee => ClassFinisher.ShatterCleave,
			HitClass.Ranged => ClassFinisher.SalvoConvergence,
			HitClass.Magic => ClassFinisher.ArcaneFeedback,
			HitClass.Summon => ClassFinisher.PackResonance,
			_ => ClassFinisher.None
		};

		public static TooltipLine Line(Mod mod, string name, string text, Color color) =>
			new(mod, name, text) { OverrideColor = color };
	}
}

using Terraria;
using Wispbound.Common.Players;

namespace Wispbound.Common.Resonance.Ui
{
	// One-time chat explanations, remembered per character.
	internal static class ResonanceHints
	{
		public static void FirstMark(Mark mark) {
			if (Main.LocalPlayer.GetModPlayer<ResonancePlayer>().TryHint(ResonancePlayer.MarkHint))
				Main.NewText($"{ResonanceGuide.Tag(mark)} {ResonanceGuide.Format("Hint.FirstMark", ResonanceGuide.MarkName(mark), CodexKey.Bound())}",
					Resonance.ColorFor(mark));
		}

		public static void FirstReaction(ReactionId id) {
			if (Main.LocalPlayer.GetModPlayer<ResonancePlayer>().TryHint(ResonancePlayer.ReactionHint))
				Main.NewText($"{ResonanceGuide.Tag(id)} {ResonanceGuide.Format("Hint.FirstReaction", ResonanceGuide.ReactionName(id), CodexKey.Bound())}",
					ReactionCatalog.ColorFor(id));
		}
	}
}

using Microsoft.Xna.Framework;

namespace Wispbound.Common.Resonance
{
	public enum ReactionId : byte
	{
		None = 0,
		BloomSpirit = 1,
		PhantomPrism = 2,
		GhostLightning = 3,
		SoulRend = 4,
		SporeShatter = 5,
		OvergrowthBurst = 6,
		Rot = 7,
		PrismStorm = 8,
		GravityCollapse = 9,
		Maelstrom = 10,
		ResonantSurge = 11,
	}

	public enum ClassFinisher : byte
	{
		None = 0,
		ShatterCleave = 1,
		SalvoConvergence = 2,
		ArcaneFeedback = 3,
		PackResonance = 4,
	}

	public static class ReactionCatalog
	{
		public static ReactionId LookupPair(Mark a, Mark b) {
			if (a == Mark.None || b == Mark.None || a == b) return ReactionId.None;
			if (a > b) (a, b) = (b, a);
			return (a, b) switch {
				(Mark.Haunt, Mark.Spore) => ReactionId.BloomSpirit,
				(Mark.Haunt, Mark.Shard) => ReactionId.PhantomPrism,
				(Mark.Haunt, Mark.Static) => ReactionId.GhostLightning,
				(Mark.Haunt, Mark.Void) => ReactionId.SoulRend,
				(Mark.Spore, Mark.Shard) => ReactionId.SporeShatter,
				(Mark.Spore, Mark.Static) => ReactionId.OvergrowthBurst,
				(Mark.Spore, Mark.Void) => ReactionId.Rot,
				(Mark.Shard, Mark.Static) => ReactionId.PrismStorm,
				(Mark.Shard, Mark.Void) => ReactionId.GravityCollapse,
				(Mark.Static, Mark.Void) => ReactionId.Maelstrom,
				_ => ReactionId.None
			};
		}

		/// <summary>Fills the marks that produce a reaction and returns how many (0 for Resonant Surge).</summary>
		public static int Ingredients(ReactionId id, System.Span<Mark> marks) {
			if (id == ReactionId.None) return 0;
			for (Mark a = Mark.Haunt; a <= Mark.Void; a++) {
				for (Mark b = a + 1; b <= Mark.Void; b++) {
					if (LookupPair(a, b) != id) continue;
					marks[0] = a; marks[1] = b;
					return 2;
				}
			}
			return 0;
		}

		public static Color ColorFor(ReactionId id, Mark fallback = Mark.None) => id switch {
			ReactionId.BloomSpirit => Color.Lerp(Resonance.ColorFor(Mark.Haunt), Resonance.ColorFor(Mark.Spore), 0.5f),
			ReactionId.PhantomPrism => Color.Lerp(Resonance.ColorFor(Mark.Haunt), Resonance.ColorFor(Mark.Shard), 0.5f),
			ReactionId.GhostLightning => Color.Lerp(Resonance.ColorFor(Mark.Haunt), Resonance.ColorFor(Mark.Static), 0.5f),
			ReactionId.SoulRend => Color.Lerp(Resonance.ColorFor(Mark.Haunt), Resonance.ColorFor(Mark.Void), 0.5f),
			ReactionId.SporeShatter => Color.Lerp(Resonance.ColorFor(Mark.Spore), Resonance.ColorFor(Mark.Shard), 0.5f),
			ReactionId.OvergrowthBurst => Color.Lerp(Resonance.ColorFor(Mark.Spore), Resonance.ColorFor(Mark.Static), 0.5f),
			ReactionId.Rot => Color.Lerp(Resonance.ColorFor(Mark.Spore), Resonance.ColorFor(Mark.Void), 0.5f),
			ReactionId.PrismStorm => Color.Lerp(Resonance.ColorFor(Mark.Shard), Resonance.ColorFor(Mark.Static), 0.5f),
			ReactionId.GravityCollapse => Color.Lerp(Resonance.ColorFor(Mark.Shard), Resonance.ColorFor(Mark.Void), 0.5f),
			ReactionId.Maelstrom => Color.Lerp(Resonance.ColorFor(Mark.Static), Resonance.ColorFor(Mark.Void), 0.5f),
			ReactionId.ResonantSurge => Resonance.ColorFor(fallback),
			_ => Color.White
		};
	}
}

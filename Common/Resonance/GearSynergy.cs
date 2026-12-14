using Wispbound.Common.Players;

namespace Wispbound.Common.Resonance
{
	// What the three slots do together; the slot UI reads the same values to light its conduits.
	public static class GearSynergy
	{
		// The equipped gear of a role (rank 0 when the slot is empty).
		public static (GearId id, int rank) In(ResonancePlayer rp, GearRole role) {
			for (int i = 0; i < 5 && !(role == GearRole.Lens && i == 4); i++) {
				GearId id = GearInfo.Of(role, i);
				if (rp.Rank(id) > 0) return (id, rp.Rank(id));
			}
			return (GearInfo.Of(role, 0), 0);
		}

		// Attunement: the Form and the Sigil share an element.
		public static bool Attuned(ResonancePlayer rp) {
			(GearId form, int fr) = In(rp, GearRole.Form);
			(GearId sigil, int sr) = In(rp, GearRole.Sigil);
			return fr > 0 && sr > 0 && GearInfo.ElementOf(form) == GearInfo.ElementOf(sigil);
		}

		// Harmony: all three slots at the top rank.
		public static bool Harmonic(ResonancePlayer rp) =>
			In(rp, GearRole.Form).rank == GearInfo.Ranks && In(rp, GearRole.Lens).rank == GearInfo.Ranks && In(rp, GearRole.Sigil).rank == GearInfo.Ranks;

		public static float Mult(ResonancePlayer rp) => (Attuned(rp) ? 1.15f : 1f) * (Harmonic(rp) ? 1.15f : 1f);
	}
}

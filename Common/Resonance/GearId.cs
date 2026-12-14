using Microsoft.Xna.Framework;

namespace Wispbound.Common.Resonance
{
	// Append only: the id is the index into ResonancePlayer.gearRank.
	public enum GearId : byte
	{
		HauntForm, SporeForm, ShardForm, StaticForm, VoidForm,
		VanguardLens, MarksmanLens, ArcanistLens, ShepherdLens,
		HauntSigil, SporeSigil, ShardSigil, StaticSigil, VoidSigil,
	}

	// Form changes the attack a weapon hit releases, Lens changes how one class reacts, Sigil changes the reactions that use one element.
	public enum GearRole : byte { Form, Lens, Sigil, Shard }

	public static class GearInfo
	{
		public const int Count = 14, Ranks = 3;

		public static GearRole RoleOf(GearId id) => id <= GearId.VoidForm ? GearRole.Form : id <= GearId.ShepherdLens ? GearRole.Lens : GearRole.Sigil;

		public static GearId Of(GearRole role, int index) => (GearId)(role switch { GearRole.Form => index, GearRole.Lens => 5 + index, _ => 9 + index });

		public static Mark ElementOf(GearId id) => RoleOf(id) switch {
			GearRole.Form => (Mark)((int)id + 1),
			GearRole.Sigil => (Mark)((int)id - 8),
			_ => Mark.None
		};

		public static HitClass ClassOf(GearId id) => RoleOf(id) == GearRole.Lens ? (HitClass)((int)id - 4) : HitClass.None;

		// Colors match the gem sprites.
		public static Color ColorOf(GearId id) => ElementOf(id) != Mark.None ? Resonance.ColorFor(ElementOf(id)) : ClassOf(id) switch {
			HitClass.Melee => new Color(255, 106, 77),
			HitClass.Ranged => new Color(91, 208, 255),
			HitClass.Magic => new Color(176, 112, 255),
			_ => new Color(111, 224, 138)
		};

		public static string Roman(int rank) => rank switch { 1 => "I", 2 => "II", _ => "III" };
	}
}

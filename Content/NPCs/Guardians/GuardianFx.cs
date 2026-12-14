using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// Every guardian attack in four beats: the caster draws her element in, lets it go in one direction, it flies,
// and it breaks where it lands. Painted rows from the element's sheet carry each beat; loose pieces cut from the
// same sheet fly with their own direction, spin and weight so nothing plays standing still.
internal static class GuardianFx
{
	private static SoundStyle Sound(GuardianElement element, int beat) => (element.Name, beat) switch {
		("Forest", 0) => SoundID.Grass with { Pitch = -0.4f },
		("Forest", 1) => SoundID.Item8 with { Pitch = -0.2f },
		("Forest", _) => SoundID.Grass with { Pitch = 0.3f },
		("Ocean", 0) => SoundID.Item85 with { Pitch = -0.3f },
		("Ocean", 1) => SoundID.Item21,
		("Ocean", _) => SoundID.Splash with { Pitch = 0.2f },
		("Desert", 0) => SoundID.Item34 with { Pitch = -0.5f },
		("Desert", 1) => SoundID.Item20,
		("Desert", _) => SoundID.Item14 with { Pitch = 0.4f },
		("Storm", 0) => SoundID.Item93 with { Pitch = -0.4f },
		("Storm", 1) => SoundID.Item122,
		("Storm", _) => SoundID.Item94 with { Pitch = 0.2f },
		("Wisp", 0) => SoundID.Item103 with { Pitch = -0.3f },
		("Wisp", 1) => SoundID.Item45,
		("Wisp", _) => SoundID.Item74 with { Pitch = 0.4f },
		("Crystal", 0) => SoundID.Item101 with { Pitch = -0.5f },
		("Crystal", 1) => SoundID.Item28,
		("Crystal", _) => SoundID.Item27,
		(_, 0) => SoundID.Item29 with { Pitch = -0.5f },
		(_, 1) => SoundID.Item9,
		_ => SoundID.Item25 with { Pitch = 0.3f },
	};

	private static ulong lastImpactSound;

	// Start of the wind-up: the painted charge plays over the caster for as long as she gathers.
	public static void Windup(Vector2 center, GuardianElement element, int ticks) {
		if (Main.dedServ) return;
		element.Fx.PlayRow(FxRow.Charge, center, ticks);
		SoundEngine.PlaySound(Sound(element, 0) with { Volume = 0.6f }, center);
	}

	// Each tick of the wind-up: pieces spiral in from a ring, more and faster as she fills up.
	public static void Gather(Vector2 center, GuardianElement element, float progress, float radius = 90f) {
		if (Main.dedServ || Main.GameUpdateCount % 3 != 0) return;
		for (int i = 0; i <= (int)(progress * 2f); i++) {
			Vector2 offset = Main.rand.NextVector2Unit() * radius * Main.rand.NextFloat(0.8f, 1.1f);
			// Inward plus a quarter turn: they swirl in instead of falling straight.
			Vector2 velocity = (-offset * 0.08f + offset.RotatedBy(MathHelper.PiOver2) * 0.03f) * (0.8f + progress);
			Piece(element, center + offset, velocity, 14, 0.94f, 0f);
		}
	}

	// The attack leaves: the painted cast aimed at the target, pieces thrown the same way, and a jolt.
	public static void Release(Vector2 origin, float angle, GuardianElement element, float power = 1f) {
		if (Main.dedServ) return;
		element.Fx.PlayRow(FxRow.Cast, origin, 20, angle);
		Vector2 forward = angle.ToRotationVector2();
		for (int i = 0; i < 6; i++)
			Piece(element, origin, forward.RotatedByRandom(0.5f) * Main.rand.NextFloat(4f, 9f) * power, 26, 0.93f, 0.06f);
		SoundEngine.PlaySound(Sound(element, 1), origin);
		VfxShake.At(origin, 2f * power, 0.4f, 1000f);
	}

	// Where an attack breaks: the painted impact and pieces that burst out and fall.
	public static void Impact(Vector2 at, GuardianElement element, float power = 1f) {
		if (Main.dedServ) return;
		// Small hits only throw pieces: the painted burst is too big for them and is never shrunk.
		if (power >= 0.8f) element.Fx.PlayRow(FxRow.Impact, at, 22);
		for (int i = 0; i < 5; i++)
			Piece(element, at, Main.rand.NextVector2Circular(5f, 5f) * power - Vector2.UnitY * 2f, 34, 0.95f, 0.18f);
		// Several attacks often break together; one sound for the volley is enough.
		if (Main.GameUpdateCount - lastImpactSound < 6) return;
		lastImpactSound = Main.GameUpdateCount;
		SoundEngine.PlaySound(Sound(element, 2) with { Volume = 0.7f }, at);
	}

	// Something that rises from the floor: the painted eruption standing on it.
	public static void Ground(Vector2 foot, GuardianElement element, float power = 1f) {
		if (Main.dedServ) return;
		element.Fx.PlayRow(FxRow.Ground, foot, 26);
		for (int i = 0; i < 4; i++)
			Piece(element, foot, new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), -Main.rand.NextFloat(4f, 7f)) * power, 34, 0.97f, 0.22f);
	}

	private static void Piece(GuardianElement element, Vector2 at, Vector2 velocity, int life, float drag, float gravity) =>
		new SheetParticle(element.Pieces, Main.rand.Next(8), 1, at, velocity, Main.rand.NextFloat(MathF.Tau), life, Color.White,
			drag, gravity, spin: Main.rand.NextFloat(-0.25f, 0.25f)).Emit();
}

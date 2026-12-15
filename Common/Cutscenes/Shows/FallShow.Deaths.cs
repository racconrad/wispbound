using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

internal sealed partial class FallShow
{
	// Solar: it boils over, throwing fire upward in bursts.
	private void Erupt() {
		for (int i = 0; i < 4; i++)
			new ShardParticle(At + new Vector2(Main.rand.NextFloat(-30f, 30f), 0f),
				new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), -Main.rand.NextFloat(5f, 13f)), Tone, Main.rand.NextFloat(0.6f, 1.2f), 50, 0.97f, 0.25f).Emit();
		if (Age % 3 == 0)
			new SmokeParticle(At, new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(2f, 5f)), new Color(90, 30, 10), 0.6f, 2.4f, 55, 0.96f, -0.04f).Emit();
		if (Age % 24 != 0) return;
		SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.3f }, At);
		new RingParticle(At, new Color(255, 220, 120), 10f, 180f, 24).Emit();
		GroundCrack.Open(At, Tone, true);
		VfxShake.At(At, 7f);
	}

	// Vortex: everything winds inward until there is nothing left to take.
	private void Swallow() {
		float close = Age / (float)Climb;
		for (int i = 0; i < 5; i++) {
			Vector2 way = (Age * 0.14f + i * MathHelper.TwoPi / 5f).ToRotationVector2();
			Vector2 from = At + way * MathHelper.Lerp(260f, 20f, close);
			Vector2 pull = way.RotatedBy(MathHelper.PiOver2) * 5f - way * 3f;
			new SparkParticle(from, pull, Tone, 1.2f, 18, 0.95f).Emit();
		}
		if (Age % 14 == 0) {
			new RingParticle(At, Tone, MathHelper.Lerp(280f, 60f, close), 8f, 26).Emit();
			SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.8f + close }, At);
		}
		if (Age != Climb - 1) return;
		SoundEngine.PlaySound(SoundID.Item94, At);
		new GlowParticle(At, Vector2.Zero, Color.White, 4f, 12).Emit();
		new RingParticle(At, Color.White, 6f, 360f, 30).Emit();
	}

	// Nebula: it opens out into slow clouds with something watching in the middle.
	private void Bloom() {
		float open = Age / (float)Climb;
		Color cloud = Color.Lerp(Tone, new Color(90, 40, 140), Main.rand.NextFloat());
		if (Age % 2 == 0)
			new SmokeParticle(At + Main.rand.NextVector2Circular(40f, 30f), Main.rand.NextVector2Circular(3.5f, 2.5f), cloud, 0.8f, 3f, 90, 0.97f).Emit();
		new GlowParticle(At + Main.rand.NextVector2Circular(220f, 130f) * open, Vector2.Zero, Tone, 0.5f, 30, 1f).Emit();
		if (Age % 22 != 0) return;
		new RingParticle(At, Tone, 10f, 240f, 40, 0f, new Vector2(1f, 0.45f)).Emit();
		new RingParticle(At, Color.White, 4f, 50f, 30).Emit();
		SoundEngine.PlaySound(SoundID.Item117 with { Pitch = 0.2f, Volume = 0.6f }, At);
	}

	// Stardust: it breaks into points that hang as a constellation, then drift apart.
	private void Shatter() {
		if (Age % 4 != 0) return;
		float spread = Ramp(Age, 0, 30) + Ramp(Age, 70, Climb) * 1.5f;
		Vector2 last = Star(8, spread);
		for (int i = 0; i < 9; i++) {
			Vector2 here = Star(i, spread);
			new GlowParticle(here, Vector2.Zero, Tone, 0.7f, 8, 1f).Emit();
			if (Age < 70) BeamParticle.Spawn(last, here, Tone * 0.7f, 6);
			last = here;
		}
		if (Age % 28 == 0) SoundEngine.PlaySound(SoundID.Item27 with { Pitch = 0.3f }, At);
	}

	private Vector2 Star(int i, float spread) =>
		At + new Vector2(MathF.Cos(i * 2.4f), MathF.Sin(i * 2.4f) * 0.7f) * (70f + i * 17f) * spread;
}

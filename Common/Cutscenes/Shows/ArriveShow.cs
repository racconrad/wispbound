using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// The answer from the sky: a column gathers over each pillar and strikes; the far ones are seen streaking away.
internal sealed class ArriveShow(int pillar) : CutsceneShow
{
	private const int Impact = 90;

	protected override int Life => 200;

	public override float Gloom => Ramp(Age, 0, 30) * (1f - Ramp(Age, Impact, Life));

	private Color Tone => Pillars.All[pillar].Color;

	public override void Update() {
		if (Age == 0) Streak();
		if (Age < Impact) Charge();
		else if (Age == Impact) Strike();
		else Settle();
		Lighting.AddLight(At, Tone.ToVector3());
	}

	// From the player's sky toward the pillar, for those too far to see it land.
	private void Streak() {
		Vector2 from = Main.LocalPlayer.Center - new Vector2(0f, 420f);
		Vector2 way = (At - from).SafeNormalize(Vector2.UnitY);
		BeamParticle.Spawn(from, from + way * 900f, Tone, 40);
		SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.5f, Volume = 0.5f }, Main.LocalPlayer.Center);
	}

	private void Charge() {
		float build = Ramp(Age, 0, Impact);
		if (Age % 30 == 0) ColumnParticle.Spawn(At, Tone, 8f + 22f * build, 40);
		for (int i = 0; i < 3; i++) {
			Vector2 way = Main.rand.NextVector2CircularEdge(1f, 1f);
			new SparkParticle(At + way * 320f, -way * (5f + 7f * build), Tone, 1f, 30, 1f).Emit();
		}
		if (Age % 30 == 0) {
			new RingParticle(At, Tone, 300f - 200f * build, 20f, 28).Emit();
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.8f + build }, At);
		}
		if (Age % 6 == 0) VfxShake.At(At, 1f + 5f * build);
	}

	private void Strike() {
		SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.6f }, At);
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.8f }, At);
		VfxShake.At(At, 16f, 0.15f, 3000f);
		ColumnParticle.Spawn(At, Tone, 120f, 90);
		for (int i = -1; i <= 1; i += 2) ColumnParticle.Spawn(At + new Vector2(i * 90f, 0f), Tone, 26f, 60, i * 0.08f);
		new GlowParticle(At, Vector2.Zero, Color.White, 6f, 24).Emit();
		for (int i = 0; i < 3; i++) new RingParticle(At, i == 0 ? Color.White : Tone, 20f, 280f + i * 220f, 30 + i * 8).Emit();
		for (int i = 0; i < 60; i++)
			new SparkParticle(At, Main.rand.NextVector2Circular(14f, 14f), Tone, 1.3f, 60, 0.95f).Emit();
	}

	private void Settle() {
		if (Age % 25 == 0) {
			new RingParticle(At, Tone, 20f, 260f, 30).Emit();
			VfxShake.At(At, 4f);
		}
		new SparkParticle(At + new Vector2(Main.rand.NextFloat(-200f, 200f), Main.rand.NextFloat(-240f, -80f)),
			new Vector2(0f, 2.5f), Tone, 1f, 45, 0.99f).Emit();
	}
}

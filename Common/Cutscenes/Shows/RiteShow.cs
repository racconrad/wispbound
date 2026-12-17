using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// The camera goes to where the Cultist fell. Four columns of light climb one after another while the sky dims and the ground
// shakes harder, then a flash and the pillars come down.
internal sealed class RiteShow : CutsceneShow
{
	private const int Settle = 60, Peak = LunarRite.Wait - 10;
	private static readonly float[] Spread = [-210f, -70f, 70f, 210f];

	protected override int Life => LunarRite.Wait + Settle;

	public override float Gloom => Ramp(Age, 0, 150) * (1f - Ramp(Age, LunarRite.Wait, Life));

	private Vector2 Foot(int pillar) => At + new Vector2(Spread[pillar], 0f);

	private static float Smooth(float t) => MathHelper.SmoothStep(0f, 1f, t);

	public override void Update() {
		float build = Ramp(Age, 0, Peak);
		float pull = Smooth(Ramp(Age, 0, 50)) * (1f - Smooth(Ramp(Age, LunarRite.Wait + 5, Life)));
		float flash = Ramp(Age, Peak - 24, Peak) * (1f - Ramp(Age, Peak, Peak + 50));
		RiteScreen.Set(At, pull, flash);
		if (Age == 0) SoundEngine.PlaySound(SoundID.Zombie105 with { Pitch = -0.5f }, At);
		if (Age % 45 == 0 && Age < Peak) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.7f + build }, At);
		if (Age % 5 == 0 && Age >= 30 && Age < Peak) VfxShake.At(At, 1f + 10f * build * build, 0.28f, 5000f);
		for (int i = 0; i < 4; i++) Rise(i, Age - (40 + i * 35));
		if (Age == Peak) Flare();
	}

	// Light climbs first as sparks, then the column holds; it thickens until the flash.
	private void Rise(int pillar, int since) {
		if (since < 0 || Age >= Peak) return;
		Color color = Pillars.All[pillar].Color;
		Vector2 foot = Foot(pillar);
		float width = 8f + 24f * Ramp(Age, 40, Peak);
		if (since == 0) {
			new RingParticle(foot, color, 10f, 110f, 26).Emit();
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.3f + pillar * 0.1f, Volume = 0.6f }, foot);
		}
		if (since >= 10 && since % 20 == 10) ColumnParticle.Spawn(foot, color, width, 36);
		for (int i = 0; i < 2; i++) {
			Vector2 start = foot + new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * width, 0f);
			new SparkParticle(start, new Vector2(0f, -Main.rand.NextFloat(12f, 22f)), color, 1.2f, 32, 1f).Emit();
		}
		if (since % 3 == 0) new GlowParticle(foot + Main.rand.NextVector2Circular(width, 8f), new Vector2(0f, -1f), color, 1.6f, 22).Emit();
		Lighting.AddLight(foot, color.ToVector3() * 1.3f);
	}

	private void Flare() {
		SoundEngine.PlaySound(SoundID.Item122, At);
		SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.4f }, At);
		VfxShake.At(At, 16f, 0.15f, 5000f);
		new GlowParticle(At, Vector2.Zero, Color.White, 6f, 26).Emit();
		for (int i = 0; i < 4; i++) {
			Color color = Pillars.All[i].Color;
			ColumnParticle.Spawn(Foot(i), color, 44f, 50);
			new RingParticle(Foot(i), color, 12f, 160f + i * 50f, 30 + i * 4).Emit();
			for (int s = 0; s < 14; s++)
				new SparkParticle(Foot(i), Main.rand.NextVector2Circular(11f, 11f), color, 1.3f, 50, 0.95f).Emit();
		}
	}
}

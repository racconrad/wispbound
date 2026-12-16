using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// Four fragments leave the Cultist, circle, meet overhead and fire a column into the sky.
internal sealed class RiteShow : CutsceneShow
{
	private const int Gather = 90, Meet = 180;

	protected override int Life => LunarRite.Wait + 30;

	public override float Gloom => Ramp(Age, 0, Meet) * (1f - Ramp(Age, LunarRite.Wait, Life));

	private Vector2 Apex => At - new Vector2(0f, 150f);

	private Vector2 Where(int i) {
		float spread = 130f * Ramp(Age, 0, 40) * (1f - Ramp(Age, Gather, Meet - 6));
		float turn = i * MathHelper.PiOver2 + Age * 0.04f + Ramp(Age, Gather, Meet) * 5f;
		Vector2 centre = Vector2.Lerp(At, Apex, Ramp(Age, Gather, Meet));
		return centre + turn.ToRotationVector2() * spread;
	}

	public override void Draw(SpriteBatch batch) {
		if (Age >= Meet) return;
		for (int i = 0; i < 4; i++) Item(batch, Pillars.All[i].Fragment, Where(i), MathF.Sin(Age * 0.1f + i) * 0.3f);
	}

	public override void Update() {
		if (Age == 0) SoundEngine.PlaySound(SoundID.Zombie105 with { Pitch = -0.5f }, At);
		if (Age < Meet) Trail();
		else if (Age == Meet) Fire();
		else if (Age % 4 == 0) {
			ColumnParticle.Spawn(Apex, Pillars.All[Age / 4 % 4].Color, 18f, 16, Main.rand.NextFloat(-0.02f, 0.02f));
			VfxShake.At(At, 4f);
		}
	}

	private void Trail() {
		for (int i = 0; i < 4; i++) {
			Color color = Pillars.All[i].Color;
			Vector2 here = Where(i);
			new SparkParticle(here + Main.rand.NextVector2Circular(8f, 8f), Vector2.Zero, color, 1f, 22, 1f).Emit();
			Lighting.AddLight(here, color.ToVector3() * 0.8f);
			if (Age % 30 == 0) new RingParticle(here, color, 6f, 44f, 20).Emit();
		}
		if (Age % 45 == 0) SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.6f + Age / (float)Meet }, At);
		if (Age > Gather && Age % 6 == 0) VfxShake.At(At, 1f + 3f * Ramp(Age, Gather, Meet));
	}

	private void Fire() {
		SoundEngine.PlaySound(SoundID.Item122, At);
		SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.4f }, At);
		VfxShake.At(At, 12f, 0.2f, 2400f);
		new GlowParticle(Apex, Vector2.Zero, Color.White, 4f, 18).Emit();
		for (int i = 0; i < 4; i++) {
			ColumnParticle.Spawn(Apex + new Vector2(i * 8f - 12f, 0f), Pillars.All[i].Color, 34f, 60, i * 0.03f - 0.045f);
			new RingParticle(Apex, Pillars.All[i].Color, 10f, 120f + i * 60f, 30 + i * 4).Emit();
		}
	}
}

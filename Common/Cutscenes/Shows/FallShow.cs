using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// Each pillar dies in its own way, then its fragment leaves for the sky.
internal sealed partial class FallShow(int pillar) : CutsceneShow
{
	private const int Climb = 110;

	protected override int Life => 200;

	private Color Tone => Pillars.All[pillar].Color;

	private Vector2 Fragment => At - new Vector2(0f, 900f * MathF.Pow(Ramp(Age, Climb, Life), 2f));

	public override void Draw(SpriteBatch batch) {
		if (Age >= Climb - 30) Item(batch, Pillars.All[pillar].Fragment, Fragment);
	}

	public override void Update() {
		if (Age == 0) Open();
		if (Age < Climb) {
			switch (pillar) {
				case 0: Erupt(); break;
				case 1: Swallow(); break;
				case 2: Bloom(); break;
				default: Shatter(); break;
			}
		}
		if (Age >= Climb - 30) {
			new SparkParticle(Fragment + Main.rand.NextVector2Circular(8f, 8f), new Vector2(0f, 2f), Tone, 1.1f, 30, 0.97f).Emit();
			Lighting.AddLight(Fragment, Tone.ToVector3());
		}
	}

	private void Open() {
		SoundEngine.PlaySound(SoundID.NPCDeath58, At);
		VfxShake.At(At, 10f, 0.2f, 2200f);
		new GlowParticle(At, Vector2.Zero, Color.White, 3f, 14).Emit();
		new RingParticle(At, Tone, 10f, 300f, 34).Emit();
		// The pillar's light, standing over the place until its fragment leaves.
		ColumnParticle.Spawn(At, Tone, 70f, Climb + 30);
	}
}

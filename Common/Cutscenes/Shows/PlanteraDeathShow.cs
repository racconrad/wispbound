using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// Follows Plantera's own death: it swells, sheds and cracks with light, then bursts into petals and spores.
internal sealed class PlanteraDeathShow(int plant) : CutsceneShow
{
	private const int End = PlanteraDying.Death + 180;
	private static readonly Color Petal = new(235, 90, 170), Leaf = new(120, 220, 70), Spore = new(210, 255, 120);

	private int time;
	private bool lost;

	public override bool Done => lost || time > End;

	public override float Gloom => Ramp(time, 0, 60) * (1f - Ramp(time, End - 90, End));

	public override void Update() {
		if (PlanteraDying.Current(out NPC npc, out int age) && npc.whoAmI == plant) (At, time) = (npc.Center, age);
		// Gone before its time, it was not a death.
		else if (time < PlanteraDying.Death - 5) { lost = true; return; }
		else time++;
		if (time < PlanteraDying.Death) Wither(time / (float)PlanteraDying.Death);
		else if (time == PlanteraDying.Death) Explode();
		else if (time < End - 60) Drift();
		Lighting.AddLight(At, 0.8f, 0.9f, 0.4f);
	}

	private void Wither(float rage) {
		int beat = Math.Max(6, (int)(34 * (1f - rage)));
		if (time % beat == 0) {
			Vector2 at = At + Main.rand.NextVector2Circular(60f, 60f);
			new GlowParticle(at, Vector2.Zero, Spore, 1f + rage, 14).Emit();
			new RingParticle(At, rage < 0.5f ? Leaf : Petal, 10f, 110f + 160f * rage, 24).Emit();
			Shards(at, 6, 6f);
			SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = -0.8f + rage }, At);
			VfxShake.At(At, 3f + 9f * rage, 0.2f, 2400f);
		}
		if (time % 28 == 0) Chunks(NPCID.PlanterasTentacle, At + Main.rand.NextVector2Circular(90f, 90f));
		if (time % 5 == 0)
			Dust.NewDust(At - new Vector2(50f), 100, 100, DustID.Plantera_Green, Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-4f, 4f), 0, default, 1.6f);
		if (time == PlanteraDying.Death - 40) SoundEngine.PlaySound(SoundID.Zombie21 with { Pitch = -0.5f }, At);
	}

	private void Explode() {
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.6f }, At);
		SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = -0.7f }, At);
		VfxShake.At(At, 22f, 0.12f, 3000f);
		new GlowParticle(At, Vector2.Zero, Color.White, 7f, 30).Emit();
		for (int i = 0; i < 5; i++) new RingParticle(At, i % 2 == 0 ? Petal : Leaf, 20f, 200f + i * 150f, 30 + i * 6).Emit();
		for (int i = 0; i < 6; i++) Chunks(NPCID.Plantera, At + Main.rand.NextVector2Circular(80f, 80f));
		Shards(At, 140, 17f);
		ColumnParticle.Spawn(At, Spore, 70f, 120);
	}

	private void Shards(Vector2 at, int count, float speed) {
		for (int i = 0; i < count; i++)
			new ShardParticle(at, Main.rand.NextVector2Circular(speed, speed), i % 3 == 0 ? Leaf : Petal,
				Main.rand.NextFloat(0.8f, 1.5f), 70, 0.96f, 0.16f).Emit();
	}

	// Spores hang over the place long after it is gone.
	private void Drift() {
		new GlowParticle(At + Main.rand.NextVector2Circular(360f, 220f), new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -0.8f), Spore, 0.5f, 60, 1f).Emit();
		if (time % 3 == 0)
			new SmokeParticle(At + Main.rand.NextVector2Circular(120f, 80f), Main.rand.NextVector2Circular(2f, 1.5f), new Color(70, 110, 40), 0.7f, 2.4f, 80, 0.97f).Emit();
	}
}

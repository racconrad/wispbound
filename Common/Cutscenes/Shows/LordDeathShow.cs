using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// Runs alongside the game's own death of the Moon Lord, on its clock: light is drawn into him while he breaks
// apart, and lets go in the four pillar colours at the moment the game throws his pieces.
internal sealed class LordDeathShow(int core) : CutsceneShow
{
	// The tick of the game's death at which the pieces fly.
	private const int Pieces = 480;
	private static readonly Color Moonlight = new(90, 240, 210);

	private int burst = -1;

	public override bool Done => burst >= 0 && Age > burst + 220;

	public override float Gloom => burst < 0 ? 0.6f * Ramp(Age, 0, 90) : 0.6f * (1f - Ramp(Age, burst + 60, burst + 200));

	public override void Update() {
		NPC npc = Main.npc[core];
		bool dying = npc.active && npc.type == NPCID.MoonLordCore && npc.ai[0] == 2f;
		if (dying) At = npc.Center;
		if (burst < 0) {
			if (dying && npc.ai[1] < Pieces) Gather(npc.ai[1] / Pieces);
			else Release();
		}
		else Ashes();
		Lighting.AddLight(At, Moonlight.ToVector3());
	}

	private void Gather(float build) {
		for (int i = 0; i < 2 + (int)(build * 6f); i++) {
			Vector2 way = Main.rand.NextVector2CircularEdge(1f, 1f);
			new SparkParticle(At + way * 560f, -way * (6f + 9f * build), Pillars.All[i % 4].Color, 1.1f, 40, 1f).Emit();
		}
		if (Age % 45 == 0) {
			new RingParticle(At, Moonlight, 560f - 300f * build, 30f, 36).Emit();
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.8f + build }, At);
		}
		if (Age % 70 == 0) ColumnParticle.Spawn(At, Pillars.All[Age / 70 % 4].Color, 10f + 30f * build, 60, Main.rand.NextFloat(-0.12f, 0.12f));
		if (Age % 8 == 0) VfxShake.At(At, 2f + 8f * build, 0.2f, 3000f);
	}

	private void Release() {
		burst = Age;
		SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.8f }, At);
		VfxShake.At(At, 24f, 0.1f, 4000f);
		new GlowParticle(At, Vector2.Zero, Color.White, 10f, 40).Emit();
		for (int i = 0; i < 6; i++) new RingParticle(At, i % 3 == 0 ? Color.White : Moonlight, 20f, 300f + i * 220f, 36 + i * 8).Emit();
		ColumnParticle.Spawn(At, Moonlight, 160f, 180);
		for (int i = 0; i < 4; i++) ColumnParticle.Spawn(At, Pillars.All[i].Color, 36f, 140, i * 0.22f - 0.33f);
		for (int i = 0; i < 100; i++)
			new SparkParticle(At, Main.rand.NextVector2Circular(20f, 20f), Pillars.All[i % 4].Color, 1.4f, 80, 0.96f).Emit();
	}

	private void Ashes() {
		if ((Age - burst) % 40 == 0) new RingParticle(At, Moonlight, 20f, 420f, 40).Emit();
		new SparkParticle(At + new Vector2(Main.rand.NextFloat(-500f, 500f), Main.rand.NextFloat(-400f, 0f)),
			new Vector2(0f, 2f), Pillars.All[Main.rand.Next(4)].Color, 1f, 70, 0.99f).Emit();
	}
}

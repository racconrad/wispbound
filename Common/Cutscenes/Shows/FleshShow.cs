using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// The doll rises burning, the Guide is pulled above it, and a ring of fire and meat closes until both give way.
internal sealed class FleshShow : CutsceneShow
{
	private static readonly Color Fire = new(255, 120, 40), Meat = new(200, 40, 60);

	protected override int Life => FleshRitual.Release + 40;

	private Vector2 Doll => At - new Vector2(0f, 24f * Ramp(Age, 0, FleshRitual.Arrival));

	private Vector2 Guide => At - new Vector2(0f, 48f);

	public override void Draw(SpriteBatch batch) {
		if (Age < FleshRitual.Release) Item(batch, ItemID.GuideVoodooDoll, Doll, (float)System.Math.Sin(Age * 0.3f) * 0.25f);
	}

	public override void Update() {
		if (Age == 0) SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.4f }, At);
		if (Age == FleshRitual.Arrival) Snatch();
		if (Age < FleshRitual.Release) Burn();
		else if (Age == FleshRitual.Release) Break();
	}

	private void Snatch() {
		SoundEngine.PlaySound(SoundID.Item8, Guide);
		SoundEngine.PlaySound(SoundID.NPCHit1 with { Pitch = -0.2f }, Guide);
		new RingParticle(Guide, Meat, 70f, 6f, 18).Emit();
		new GlowParticle(Guide, Vector2.Zero, Fire, 1.8f, 16).Emit();
	}

	private void Burn() {
		float rage = Ramp(Age, 0, FleshRitual.Release);
		Flame(Doll, 1 + (int)(rage * 3f));
		if (Age < FleshRitual.Arrival) return;
		Flame(Guide, 2 + (int)(rage * 3f));
		// Pieces drawn in from a ring that keeps tightening.
		float radius = MathHelper.Lerp(190f, 60f, rage);
		for (int i = 0; i < 3; i++) {
			Vector2 way = (Age * 0.07f + i * MathHelper.TwoPi / 3f).ToRotationVector2();
			new SparkParticle(Guide + way * radius, -way * 1.5f, i % 2 == 0 ? Fire : Meat, 1.1f, 26, 0.98f).Emit();
			Dust.NewDustPerfect(Guide + way * radius, DustID.Blood, way.RotatedBy(MathHelper.PiOver2) * 3f, 0, default, 1.6f).noGravity = true;
		}
		if (Age % 30 == 0) {
			new RingParticle(Guide, Meat, radius + 60f, 20f, 28).Emit();
			SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.6f + rage * 0.5f }, Guide);
		}
		if (Age % 8 == 0) VfxShake.At(At, 1f + 5f * rage);
	}

	private static void Flame(Vector2 at, int count) {
		for (int i = 0; i < count; i++)
			Dust.NewDustPerfect(at + Main.rand.NextVector2Circular(10f, 18f), DustID.Torch,
				new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), -Main.rand.NextFloat(1f, 3.5f)), 0, default, 1.8f).noGravity = true;
		Lighting.AddLight(at, 1f, 0.45f, 0.15f);
	}

	// The gore is the Guide's own; this is what rides out with it.
	private void Break() {
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.6f }, Guide);
		SoundEngine.PlaySound(SoundID.NPCDeath10 with { Pitch = -0.5f }, Guide);
		VfxShake.At(At, 12f, 0.2f, 2200f);
		new GlowParticle(Guide, Vector2.Zero, Color.White, 3.6f, 14).Emit();
		new RingParticle(Guide, Meat, 12f, 320f, 34).Emit();
		new RingParticle(Guide, Fire, 8f, 220f, 26).Emit();
		for (int i = 0; i < 40; i++)
			new ShardParticle(Guide, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 11f), i % 2 == 0 ? Meat : Fire,
				Main.rand.NextFloat(0.7f, 1.3f), 50, 0.95f, 0.2f).Emit();
		for (int i = 0; i < 18; i++)
			new SmokeParticle(Guide, Main.rand.NextVector2Circular(4f, 4f), new Color(60, 12, 16), 0.7f, 2.6f, 60, 0.93f, -0.03f).Emit();
	}
}

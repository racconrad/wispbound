using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Bosses;

internal static class BossVfxSky
{
	private static readonly Color RadiantWhite = new(255, 245, 212);
	private static readonly Color SilverMist = new(214, 220, 255);

	public static void AlkonostIntro(NPC npc, Color color) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Center, color, 16f, 130f, 30).Emit();
		new RingParticle(npc.Center, RadiantWhite, 8f, 92f, 24).Emit();
		for (int i = 0; i < 12; i++) {
			Vector2 d = (MathHelper.TwoPi * i / 12f).ToRotationVector2();
			new SparkParticle(npc.Center + d * 18f, d * 5.8f - Vector2.UnitY * 1.5f, i % 2 == 0 ? color : RadiantWhite, 1.25f, 24).Emit();
		}
	}

	public static void AlkonostPhase(NPC npc, Color color) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, color, 18f, 175f, 34).Emit();
		new RingParticle(npc.Center, RadiantWhite, 12f, 125f, 26).Emit();
		for (int i = 0; i < 16; i++) {
			Vector2 d = (MathHelper.TwoPi * i / 16f).ToRotationVector2();
			new SparkParticle(npc.Center, d * 7.2f, color, 1.35f, 26).Emit();
		}
	}

	public static void AlkonostDeath(NPC npc, Color color) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, RadiantWhite, 24f, 195f, 40).Emit();
		for (int i = 0; i < 18; i++) {
			Vector2 v = new(Main.rand.NextFloat(-3.5f, 3.5f), -Main.rand.NextFloat(3f, 7f));
			new GlowParticle(npc.Center + Main.rand.NextVector2Circular(32f, 32f), v, i % 2 == 0 ? color : RadiantWhite, 1.3f, 46, 0.96f, -0.05f).Emit();
			if (i % 3 == 0) new RibbonParticle(npc.Center, v * 0.9f, color, 9f, 36, 0.05f).Emit();
		}
	}

	public static void AlkonostTick(NPC npc, in VfxTrail trail, Color color, bool phase2) {
		int verse = (int)npc.ai[1];
		int timer = (int)npc.ai[2];
		if (npc.velocity.LengthSquared() > 25f)
			VfxTrails.QueueNpc(npc.Center, trail, color, RadiantWhite * 0.4f, phase2 ? 5f : 3.5f, 0.35f, VfxTrails.TrailShape.Plume);

		if (verse == 0 && timer < 48 && timer % 6 == 0) {
			new SparkParticle(npc.Center + new Vector2(Main.rand.NextFloat(-42f, 42f), Main.rand.NextFloat(-24f, 24f)),
				new Vector2(npc.spriteDirection * 4.5f, 0f), color, 1.05f, 16).Emit();
		}
		else if (verse == 0 && timer >= 48 && timer <= 48 + (npc.ai[0] == 2f ? 14 : 18) * 4
			&& (timer - 48) % (npc.ai[0] == 2f ? 14 : 18) == 0) {
			for (int i = -1; i <= 1; i++)
				new SparkParticle(npc.Center + new Vector2(0f, i * 12f), new Vector2(npc.spriteDirection * 6f, 0f), RadiantWhite, 1f, 16).Emit();
		}
		else if (verse == 1) {
			if (timer < 48 && timer % 6 == 0)
				new RibbonParticle(npc.Center + new Vector2(Main.rand.NextFloat(-45f, 45f), 20f), new Vector2(0f, -4.5f), color, 8f, 24, 0.04f).Emit();
			if (timer == 48) {
				VfxShake.Cue(npc.Center);
				new RingParticle(npc.Center, color, 16f, 120f, 26).Emit();
			}
		}
		else if (verse == 2 && timer < 48 && timer % 5 == 0) {
			float a = timer * 0.25f;
			new GlowParticle(npc.Center + a.ToRotationVector2() * 34f, new Vector2(0f, -3.5f), RadiantWhite, 0.95f, 20).Emit();
		}
		else if (verse == 2 && timer == 48) {
			for (int i = -2; i <= 2; i++)
				new RibbonParticle(npc.Center + new Vector2(i * 18f, 12f), -Vector2.UnitY * 6f, color, 7f, 24, i * 0.025f).Emit();
		}
	}

	public static void SirinIntro(NPC npc, Color color) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Center, color, 18f, 130f, 34, aspect: new Vector2(1.4f, 0.55f)).Emit();
		for (int i = 0; i < 10; i++) {
			Vector2 off = new(Main.rand.NextFloat(-56f, 56f), Main.rand.NextFloat(-32f, 12f));
			new RibbonParticle(npc.Center + off, new Vector2(Main.rand.NextFloat(-1.2f, 1.2f), Main.rand.NextFloat(2.2f, 4.2f)),
				i % 2 == 0 ? color : SilverMist, 9f, 36, Main.rand.NextFloat(-0.04f, 0.04f)).Emit();
		}
	}

	public static void SirinPhase(NPC npc, Color color) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, color, 14f, 165f, 36, aspect: new Vector2(1.45f, 0.55f)).Emit();
		new RingParticle(npc.Center, SilverMist, 12f, 115f, 28, aspect: new Vector2(1.45f, 0.55f)).Emit();
		for (int i = 0; i < 14; i++)
			new RibbonParticle(npc.Center + Main.rand.NextVector2Circular(44f, 24f), new Vector2(Main.rand.NextFloat(-2f, 2f), 4.2f), color, 10f, 34, 0.04f).Emit();
	}

	public static void SirinDeath(NPC npc, Color color) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, color, 20f, 185f, 42, aspect: new Vector2(1.5f, 0.6f)).Emit();
		for (int i = 0; i < 18; i++) {
			Vector2 v = new(Main.rand.NextFloat(-2.6f, 2.6f), Main.rand.NextFloat(1.8f, 5.4f));
			new GlowParticle(npc.Center + Main.rand.NextVector2Circular(36f, 36f), v, i % 2 == 0 ? color : SilverMist, 1.3f, 48, 0.96f, 0.04f).Emit();
		}
	}

	public static void SirinTick(NPC npc, in VfxTrail trail, Color color, bool phase2) {
		int verse = (int)npc.ai[1];
		int timer = (int)npc.ai[2];
		if (npc.velocity.LengthSquared() > 25f)
			VfxTrails.QueueNpc(npc.Center, trail, SilverMist, color, phase2 ? 22f : 16f, 0.5f, VfxTrails.TrailShape.Taper);

		if (verse == 0 && timer < 48 && timer % 5 == 0) {
			new GlowParticle(npc.Center + Main.rand.NextVector2Circular(42f, 20f), new Vector2(0f, 2.8f), SilverMist, 0.9f, 22, 0.95f, 0.05f).Emit();
		}
		else if (verse == 0 && timer == 48) {
			for (int side = -1; side <= 1; side += 2)
				new RibbonParticle(npc.Center + new Vector2(side * 32f, -20f), new Vector2(-side * 3f, 4f), SilverMist, 8f, 24, side * 0.04f).Emit();
		}
		else if (verse == 1 && timer < 48 && timer % 6 == 0) {
			Vector2 off = Main.rand.NextVector2CircularEdge(48f, 48f);
			new RibbonParticle(npc.Center + off, -off * 0.1f, color, 8f, 18, 0.09f).Emit();
		}
		else if (verse == 1 && timer >= 48 && timer <= 48 + (npc.ai[0] == 2f ? 22 : 28) * 3
			&& (timer - 48) % (npc.ai[0] == 2f ? 22 : 28) == 0) {
			for (int side = -1; side <= 1; side += 2)
				new RibbonParticle(npc.Center + new Vector2(0f, side * 24f), new Vector2(npc.spriteDirection * 4f, side * 1.5f), color, 8f, 22, -side * 0.07f).Emit();
		}
		else if (verse == 2) {
			if (timer < 48 && timer % 6 == 0)
				new SmokeParticle(npc.Bottom + new Vector2(Main.rand.NextFloat(-40f, 40f), 0f), new Vector2(0f, -0.8f), color, 0.7f, 1.6f, 28, 0.94f, -0.01f, additive: true).Emit();
			if (timer == 48) {
				VfxShake.Cue(npc.Center);
				new RingParticle(npc.Bottom, color, 16f, 145f, 30, aspect: new Vector2(1.6f, 0.48f)).Emit();
			}
		}
	}
}

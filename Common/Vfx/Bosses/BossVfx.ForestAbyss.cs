using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Bosses;

internal static class BossVfxForestAbyss
{
	private static readonly Color LanternAmber = new(255, 214, 118);

	public static void ElderIntro(NPC npc, Color color) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Center, LanternAmber, 18f, 120f, 32).Emit();
		new RingParticle(npc.Center, color, 10f, 88f, 26).Emit();
		for (int i = 0; i < 10; i++) {
			float a = MathHelper.TwoPi * i / 10f;
			new RibbonParticle(npc.Center + a.ToRotationVector2() * 18f, a.ToRotationVector2() * 4.2f - Vector2.UnitY * 1.4f,
				i % 2 == 0 ? color : LanternAmber, 10f, 34, i % 2 == 0 ? 0.07f : -0.07f).Emit();
		}
	}

	public static void ElderPhase(NPC npc, Color color) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, LanternAmber, 130f, 10f, 24, darkCore: true).Emit();
		new RingParticle(npc.Center, color, 20f, 155f, 34).Emit();
		for (int i = 0; i < 14; i++) {
			float a = MathHelper.TwoPi * i / 14f;
			new RibbonParticle(npc.Center, a.ToRotationVector2() * 5.2f, color, 11f, 36, 0.06f).Emit();
		}
	}

	public static void ElderDeath(NPC npc, Color color) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, color, 24f, 190f, 44).Emit();
		for (int i = 0; i < 18; i++) {
			Vector2 v = new(Main.rand.NextFloat(-3.4f, 3.4f), -Main.rand.NextFloat(2.2f, 6.2f));
			new GlowParticle(npc.Center + Main.rand.NextVector2Circular(36f, 36f), v, i % 3 == 0 ? LanternAmber : color, 1.35f, 52, 0.96f, -0.04f).Emit();
			if (i % 2 == 0) new RibbonParticle(npc.Center, v * 1.15f, color, 10f, 42, Main.rand.NextFloat(-0.08f, 0.08f)).Emit();
		}
	}

	public static void ElderTick(NPC npc, in VfxTrail trail, Color color, bool phase2) {
		int attack = (int)npc.ai[1];
		int timer = (int)npc.ai[2];
		if (phase2 && attack == 0) return; // A trail would identify the real Masquerade wisp.

		if (attack == 0 && timer < 60 && timer % 5 == 0) {
			Vector2 off = Main.rand.NextVector2CircularEdge(52f, 52f);
			new SparkParticle(npc.Center + off, -off * 0.12f, LanternAmber, 0.9f, 14).Emit();
		}
		else if (attack == 0 && timer >= 60) {
			VfxTrails.QueueNpc(npc.Center, trail, Color.White, color, 24f, 0.65f, VfxTrails.TrailShape.Taper);
		}
		else if (attack == 1) {
			if (timer < 60 && timer % 4 == 0)
				new GlowParticle(npc.Center + Main.rand.NextVector2Circular(28f, 28f), new Vector2(0f, 2.8f), phase2 ? color : LanternAmber, 0.95f, 20).Emit();
			if (timer == 60) {
				VfxShake.Cue(npc.Center);
				new RingParticle(npc.Center, phase2 ? color : LanternAmber, 14f, 96f, 22).Emit();
			}
		}
		else if (attack == 2 && timer % (phase2 ? 34 : 40) >= (phase2 ? 22 : 28) && timer % 4 == 0
			&& timer < (phase2 ? 136 : 120)) {
			Vector2 off = Main.rand.NextVector2CircularEdge(36f, 36f);
			new GlowParticle(npc.Center + off, -off * 0.1f, color, 0.7f, 14).Emit();
		}
		else if (attack == 2 && timer > 0 && timer % (phase2 ? 34 : 40) == 0 && timer <= (phase2 ? 136 : 120)) {
			for (int i = 0; i < 4; i++)
				new RibbonParticle(npc.Center, Main.rand.NextVector2CircularEdge(4.5f, 4.5f), color, 9f, 28, 0.08f).Emit();
		}
	}

	public static void SovereignIntro(NPC npc, Color color) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Center, color, 165f, 12f, 30, darkCore: true).Emit();
		for (int i = 0; i < 12; i++) {
			Vector2 off = (MathHelper.TwoPi * i / 12f).ToRotationVector2() * 115f;
			new ShardParticle(npc.Center + off, -off * 0.075f, color, 1.3f, 28, 0.95f, 0f).Emit();
		}
	}

	public static void SovereignPhase(NPC npc, Color color) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, color, 185f, 8f, 26, darkCore: true).Emit();
		new RingParticle(npc.Center, Color.White, 16f, 145f, 32).Emit();
		for (int i = 0; i < 16; i++) {
			Vector2 dir = (MathHelper.TwoPi * i / 16f).ToRotationVector2();
			new ShardParticle(npc.Center + dir * 24f, dir * 6.5f, color, 1.4f, 30, 0.92f, 0f).Emit();
		}
	}

	public static void SovereignDeath(NPC npc, Color color) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, color, 210f, 6f, 34, darkCore: true).Emit();
		for (int i = 0; i < 20; i++) {
			Vector2 dir = (MathHelper.TwoPi * i / 20f).ToRotationVector2();
			new ShardParticle(npc.Center, dir * Main.rand.NextFloat(4f, 8.5f), color, 1.5f, 42, 0.93f, 0f).Emit();
			if (i % 2 == 0) new SparkParticle(npc.Center + dir * 80f, -dir * 4.5f, color, 1.2f, 26).Emit();
		}
	}

	public static void SovereignTick(NPC npc, Color color, bool phase2) {
		if (Main.GameUpdateCount % 7 != 0 || npc.Opacity < 0.5f) return;
		new GlowParticle(npc.Center + Main.rand.NextVector2Circular(34f, 38f), new Vector2(0f, -Main.rand.NextFloat(0.5f, 1.4f)),
			color, 0.6f, 40, 0.97f).Emit();
	}
}

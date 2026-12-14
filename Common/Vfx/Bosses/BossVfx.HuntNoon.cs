using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Bosses;

internal static class BossVfxHuntNoon
{
	private static readonly Color ColdBone = new(220, 248, 255);
	private static readonly Color ScorchRed = new(255, 130, 95);

	public static void HuntIntro(NPC npc, Color c) {
		VfxShake.Directional(npc.Center, new Vector2(npc.spriteDirection, 0f), 5.5f);
		new RingParticle(npc.Center, c, 14f, 125f, 28, aspect: new Vector2(1.4f, 0.75f)).Emit();
		for (int i = 0; i < 12; i++)
			new SparkParticle(npc.Center, new Vector2(npc.spriteDirection * Main.rand.NextFloat(4f, 8.5f), Main.rand.NextFloat(-2.5f, 2.5f)), i % 2 == 0 ? c : ColdBone, 1.25f, 22).Emit();
		for (int i = 0; i < 6; i++)
			new SmokeParticle(npc.Bottom, new Vector2(-npc.spriteDirection * Main.rand.NextFloat(1.5f, 3.5f), -0.6f), c, 0.8f, 2f, 32, additive: true).Emit();
	}

	public static void HuntPhase(NPC npc, Color c) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, c, 20f, 170f, 30, aspect: new Vector2(1.4f, 0.75f)).Emit();
		for (int i = 0; i < 14; i++)
			new SparkParticle(npc.Center, (MathHelper.TwoPi * i / 14f).ToRotationVector2() * 7.5f, ColdBone, 1.3f, 22).Emit();
	}

	public static void HuntDeath(NPC npc, Color c) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, c, 24f, 190f, 42, aspect: new Vector2(1.4f, 0.75f)).Emit();
		for (int i = 0; i < 16; i++) {
			new RibbonParticle(npc.Center + Main.rand.NextVector2Circular(30f, 30f), new Vector2(npc.spriteDirection * Main.rand.NextFloat(4f, 8f), Main.rand.NextFloat(-2f, 2f)), c, 10f, 34, 0.04f).Emit();
			if (i % 2 == 0) new SmokeParticle(npc.Center, Main.rand.NextVector2Circular(3f, 2f), ColdBone, 1f, 2.4f, 38, additive: true).Emit();
		}
	}

	public static void HuntTick(NPC npc, in VfxTrail trail, Color c, bool p2) {
		// EventChampion advances its timer after executing the attack.
		int timer = (int)npc.ai[0] - 1, state = (int)npc.ai[1];
		if (timer < 0) return;
		if (state == 0 && timer % 5 == 0)
			new SparkParticle(npc.Bottom, new Vector2(-npc.spriteDirection * 4.5f, Main.rand.NextFloat(-1.8f, 0.4f)), c, 1f, 14).Emit();
		else if (state == 1) {
			if (timer == 0) VfxShake.Directional(npc.Center, new Vector2(npc.spriteDirection, 0f), 4.5f);
			VfxTrails.QueueNpc(npc.Center, trail, ColdBone, c, p2 ? 28f : 22f, 0.68f, VfxTrails.TrailShape.Blade);
			if (timer % 4 == 0) new SmokeParticle(npc.Bottom, new Vector2(-npc.velocity.X * 0.2f, -0.5f), c, 0.7f, 1.6f, 22, additive: true).Emit();
		}
		else if (state == 2 && timer < 60 && timer % 15 == 0)
			new RingParticle(npc.Top, ColdBone, 10f, 74f, 20).Emit();
		else if (state == 3 && timer < 36 && timer % 6 == 0) {
			for (int side = -1; side <= 1; side += 2)
				new RibbonParticle(npc.Center + new Vector2(side * 48f, 8f), new Vector2(-side * 3f, -1f), c, 6f, 18, side * 0.08f).Emit();
		}
		else if (state == 3 && (timer == 36 || (p2 && timer == 78)))
			new RingParticle(npc.Center, c, 16f, 115f, 26, aspect: new Vector2(1.5f, 0.55f)).Emit();
	}

	public static void PoludnitsaIntro(NPC npc, Color c) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Center, c, 14f, 125f, 28).Emit();
		for (int i = 0; i < 10; i++)
			new SmokeParticle(npc.Bottom + Main.rand.NextVector2Circular(28f, 10f), new Vector2(Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1.5f, 3.5f)), c, 0.8f, 2f, 36, additive: true).Emit();
	}

	public static void PoludnitsaPhase(NPC npc, Color c) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, Color.White, 16f, 160f, 28).Emit();
		for (int i = 0; i < 14; i++)
			new ShardParticle(npc.Center, (MathHelper.TwoPi * i / 14f).ToRotationVector2() * 6.5f, c, 1.4f, 28, 0.92f, 0f).Emit();
	}

	public static void PoludnitsaDeath(NPC npc, Color c) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, c, 24f, 190f, 42).Emit();
		for (int i = 0; i < 16; i++) {
			new ShardParticle(npc.Center + Main.rand.NextVector2Circular(28f, 28f), new Vector2(Main.rand.NextFloat(-3.5f, 3.5f), -Main.rand.NextFloat(2f, 5.5f)), c, 1.35f, 40, 0.95f, -0.02f).Emit();
			if (i % 2 == 0) new SmokeParticle(npc.Center, new Vector2(Main.rand.NextFloat(-2f, 2f), -2.5f), c, 0.9f, 2.3f, 42, additive: true).Emit();
		}
	}

	public static void PoludnitsaTick(NPC npc, Color c, bool p2) {
		// EventChampion advances its timer after executing the attack.
		int timer = (int)npc.ai[0] - 1, state = (int)npc.ai[1];
		if (timer < 0) return;
		if (state == 0 && timer < 26 && timer % 6 == 0)
			new SmokeParticle(npc.Center, -Vector2.UnitY * 2f, c, 0.6f, 1.5f, 18, additive: true).Emit();
		else if (state == 0 && timer == 27) {
			new RingParticle(npc.Center, c, 10f, 78f, 20).Emit();
			for (int i = 0; i < 6; i++)
				new ShardParticle(npc.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 4.5f, c, 1f, 18, 0.9f, 0f).Emit();
		}
		else if (state == 1 && timer < 40 && timer % 6 == 0) {
			Vector2 hand = npc.Center + new Vector2(npc.direction * 22f, -6f);
			new ShardParticle(hand + Main.rand.NextVector2Circular(14f, 14f), Main.rand.NextVector2Circular(2.5f, 2.5f), c, 1f, 16, 0.9f, 0f).Emit();
		}
		else if (state == 1 && timer == 40) {
			for (int side = -1; side <= 1; side += 2)
				new RibbonParticle(npc.Center, new Vector2(npc.direction * 5f, side * 3f), c, 8f, 18, side * 0.15f).Emit();
		}
		else if (state == 2 && timer < 30 && timer % 6 == 0)
			new GlowParticle(npc.Bottom + new Vector2(Main.rand.NextFloat(-34f, 34f), 0f), new Vector2(0f, -3.2f), c, 1f, 22).Emit();
		else if (state == 3 && timer >= 60 && timer <= 102 && timer % 10 == 0)
			new RingParticle(npc.Center, ScorchRed, 18f, 125f, 20).Emit();
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Bosses;

internal static class BossVfxNoon
{
	private static readonly Color ScorchRed = new(255, 130, 95);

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

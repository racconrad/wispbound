using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Bosses;

internal static class BossVfxStorm
{
	private static readonly Color ArcWhite = new(220, 248, 255);

	public static void RaijuIntro(NPC npc, Color c) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Center, c, 12f, 125f, 22).Emit();
		for (int i = 0; i < 14; i++)
			new SparkParticle(npc.Center, Main.rand.NextVector2CircularEdge(7f, 7f), i % 2 == 0 ? c : ArcWhite, 1.3f, 18, 0.88f).Emit();
	}

	public static void RaijuPhase(NPC npc, Color c) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, c, 14f, 165f, 24).Emit();
		for (int i = 0; i < 18; i++)
			new SparkParticle(npc.Center, (MathHelper.TwoPi * i / 18f).ToRotationVector2() * 8.5f, c, 1.35f, 20, 0.88f).Emit();
	}

	public static void RaijuDeath(NPC npc, Color c) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, c, 190f, 10f, 42).Emit();
		for (int i = 0; i < 20; i++)
			new SparkParticle(npc.Center, Main.rand.NextVector2CircularEdge(9f, 9f), i % 2 == 0 ? c : ArcWhite, 1.45f, 26, 0.9f).Emit();
	}

	public static void RaijuTick(NPC npc, in VfxTrail trail, Color c, bool p2) {
		// EventChampion advances its timer after executing the attack.
		int timer = (int)npc.ai[0] - 1, state = (int)npc.ai[1];
		if (timer < 0) return;
		if (state is 0 or 2 or 4)
			VfxTrails.QueueNpc(npc.Center, trail, c, ArcWhite * 0.45f, state == 2 ? 4f : 2.5f, 0.4f, VfxTrails.TrailShape.Bolt);
		if (state == 1 && timer % 4 == 0)
			new SparkParticle(npc.Center + Main.rand.NextVector2CircularEdge(34f, 34f), Main.rand.NextVector2Circular(4f, 4f), c, 1.05f, 12).Emit();
		else if (state == 2 && timer % 12 == 0)
			VfxShake.Cue(npc.Center);
		else if (state == 3 && timer < 38 && timer % 5 == 0) {
			Vector2 off = Main.rand.NextVector2CircularEdge(42f, 42f);
			new SparkParticle(npc.Center + off, -off * 0.14f, c, 1f, 12).Emit();
		}
		else if (state == 5 && timer == 0) {
			VfxShake.HeavySlam(npc.Bottom);
			GroundCrack.Open(npc.Bottom, c, true, 1);
			new RingParticle(npc.Bottom, c, 18f, 175f, 26, aspect: new Vector2(1.8f, 0.42f)).Emit();
			for (int i = 0; i < 12; i++)
				new SparkParticle(npc.Bottom, new Vector2(Main.rand.NextFloat(-7f, 7f), -Main.rand.NextFloat(2.5f, 7f)), c, 1.25f, 18).Emit();
		}
		else if (state == 5 && timer > 0 && timer <= 60 && timer % 20 == 0)
			new RingParticle(npc.Bottom, ArcWhite, 8f, 35f + timer * 2f, 14, aspect: new Vector2(1.8f, 0.3f)).Emit();
	}
}

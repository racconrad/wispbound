using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Bosses;

// The dungeon's keepers: the Librarian in loose pages and candle light, the Custodian in iron, sparks and stone.
internal static class BossVfxKeepers
{
	private static readonly Color Parchment = new(235, 215, 170), Ink = new(70, 90, 160);
	private static readonly Color Iron = new(150, 165, 190), Forge = new(255, 170, 90);

	public static void LibrarianIntro(NPC npc, Color c) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Center, Ink, 12f, 140f, 30).Emit();
		Pages(npc.Center, 16, 4.5f);
	}

	public static void LibrarianPhase(NPC npc, Color c) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, Parchment, 18f, 170f, 30).Emit();
		new RingParticle(npc.Center, Ink, 10f, 110f, 24, darkCore: true).Emit();
		Pages(npc.Center, 22, 6f);
	}

	public static void LibrarianDeath(NPC npc, Color c) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, Parchment, 24f, 210f, 44).Emit();
		Pages(npc.Center, 36, 7f);
		for (int i = 0; i < 10; i++)
			new SmokeParticle(npc.Center + Main.rand.NextVector2Circular(30f, 30f), new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), -2f), Ink, 0.8f, 2.2f, 46, additive: true).Emit();
	}

	// ai2 is the act (Idle, Step, Shelf, Seal, Volley, Index) and ai1 the ticks into it.
	public static void LibrarianTick(NPC npc, Color c) {
		int act = (int)npc.ai[2], t = (int)npc.ai[1];
		switch (act) {
			// Pages gather where it stands before it steps away, then scatter where it lands.
			case 1 when t < 18 && t % 4 == 0:
				Vector2 off = Main.rand.NextVector2CircularEdge(46f, 46f);
				new GlowParticle(npc.Center + off, -off * 0.08f, Parchment, 0.8f, 14).Emit();
				break;
			case 1 when t == 19:
				Pages(npc.Center, 8, 3.5f);
				break;
			case 2 or 5 when t < 24 && t % 6 == 0:
				new ShardParticle(npc.Center + new Vector2(Main.rand.NextFloat(-30f, 30f), -20f), new Vector2(0f, -2.5f), Parchment, 0.9f, 18, 0.92f, 0f).Emit();
				break;
			case 3 when t == 21:
				new RingParticle(npc.Center, Ink, 40f, 6f, 18, darkCore: true).Emit();
				break;
			case 4 when t < 8:
				new GlowParticle(npc.Center + Main.rand.NextVector2Circular(20f, 20f), Vector2.Zero, Ink, 1.1f, 12).Emit();
				break;
		}
	}

	public static void CustodianIntro(NPC npc, Color c) {
		VfxShake.BossIntro(npc.Center);
		new RingParticle(npc.Bottom, Iron, 14f, 150f, 28).Emit();
		Sparks(npc.Center, 14, 6f);
	}

	public static void CustodianPhase(NPC npc, Color c) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, Forge, 16f, 175f, 30).Emit();
		Sparks(npc.Center, 22, 8f);
		Rubble(npc.Bottom, 10);
	}

	public static void CustodianDeath(NPC npc, Color c) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, Iron, 24f, 220f, 44).Emit();
		Sparks(npc.Center, 30, 9f);
		Rubble(npc.Center, 18);
	}

	// ai2 % 100 is the act (Idle, Yank, Toll, Call, CallToll, Leap, Shackle, Arc, Flick) and ai1 the ticks into it.
	public static void CustodianTick(NPC npc, Color c) {
		int act = (int)npc.ai[2] % 100, t = (int)npc.ai[1];
		switch (act) {
			// The bell gathers before each toll.
			case 2 or 4 when t < 20 && t % 5 == 0:
				new RingParticle(npc.Center, Forge, 70f, 20f, 14).Emit();
				break;
			case 1 or 6 or 7 when t < 28 && t % 4 == 0:
				Vector2 hand = npc.Center + new Vector2(npc.direction * 30f, 0f);
				new SparkParticle(hand, Main.rand.NextVector2Circular(3f, 3f), Forge, 0.8f, 12, 0.88f).Emit();
				break;
			case 5 when t < 10 && t % 3 == 0:
			case 8 when t < 24 && t % 6 == 0:
				Rubble(npc.Bottom, 2);
				break;
		}
	}

	private static void Pages(Vector2 at, int count, float speed) {
		for (int i = 0; i < count; i++) {
			Vector2 dir = (MathHelper.TwoPi * i / count + Main.rand.NextFloat(0.2f)).ToRotationVector2();
			new ShardParticle(at, dir * speed * Main.rand.NextFloat(0.6f, 1f), Parchment, 1.1f, 34, 0.93f, 0.04f).Emit();
		}
	}

	private static void Sparks(Vector2 at, int count, float speed) {
		for (int i = 0; i < count; i++)
			new SparkParticle(at, Main.rand.NextVector2CircularEdge(speed, speed) * Main.rand.NextFloat(0.5f, 1f), Forge, 1.1f, 22, 0.9f).Emit();
	}

	private static void Rubble(Vector2 at, int count) {
		for (int i = 0; i < count; i++)
			new ShardParticle(at + Main.rand.NextVector2Circular(30f, 8f), new Vector2(Main.rand.NextFloat(-3f, 3f), -Main.rand.NextFloat(2f, 5f)), Iron, 1f, 30, 0.97f, 0.2f).Emit();
	}
}

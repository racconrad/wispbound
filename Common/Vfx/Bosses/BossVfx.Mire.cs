using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Bosses;

// The Mire Prism: crystal splinters and swamp steam. Its decoy break and reveal are staged by the boss itself.
internal static class BossVfxMire
{
	private static readonly Color Crystal = new(190, 255, 210), Bog = new(70, 150, 80);

	public static void PrismIntro(NPC npc, Color c) {
		new RingParticle(npc.Center, Crystal, 12f, 130f, 28).Emit();
		Steam(npc.Bottom, 12);
	}

	public static void PrismPhase(NPC npc, Color c) {
		VfxShake.BossPhase(npc.Center);
		new RingParticle(npc.Center, Color.White, 16f, 180f, 30).Emit();
		Splinters(npc.Center, 18, 7f);
	}

	public static void PrismDeath(NPC npc, Color c) {
		VfxShake.BossDeath(npc.Center);
		new RingParticle(npc.Center, Crystal, 24f, 230f, 46).Emit();
		Splinters(npc.Center, 34, 9f);
		Steam(npc.Center, 16);
	}

	// ai0 is the act (Rise, Idle, Wind, Shatter, Heat, Swarm, Reveal) and ai1 the ticks into it.
	public static void PrismTick(NPC npc, Color c) {
		int act = (int)npc.ai[0], t = (int)npc.ai[1];
		switch (act) {
			// Overheated after the swarm: it vents, which is the window to hit it.
			case 4 when t % 5 == 0:
				Steam(npc.Center + new Vector2(0f, -npc.height * 0.4f), 1);
				break;
			case 2 when t % 6 == 0:
				new GlowParticle(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.4f, npc.height * 0.4f), new Vector2(0f, -1f), Crystal, 0.8f, 16).Emit();
				break;
		}
	}

	private static void Splinters(Vector2 at, int count, float speed) {
		for (int i = 0; i < count; i++)
			new ShardParticle(at, (MathHelper.TwoPi * i / count).ToRotationVector2() * speed * Main.rand.NextFloat(0.6f, 1f), Crystal, 1.3f, 32, 0.93f, 0.05f).Emit();
	}

	private static void Steam(Vector2 at, int count) {
		for (int i = 0; i < count; i++)
			new SmokeParticle(at + Main.rand.NextVector2Circular(24f, 8f), new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(1.5f, 3f)), Bog, 0.7f, 1.9f, 38, additive: true).Emit();
	}
}

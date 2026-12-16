using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// Effects made of what the boss is made of, at the spot where it happens.
public partial class BossTell
{
	private static (int Dust, Color Tint) Matter(int type) => type switch {
		NPCID.KingSlime => (DustID.t_Slime, new Color(60, 120, 255, 100)),
		NPCID.QueenSlimeBoss => (DustID.t_Slime, new Color(255, 110, 210, 100)),
		NPCID.QueenBee => (DustID.Honey2, default),
		NPCID.Plantera => (DustID.JungleGrass, default),
		NPCID.DD2DarkMageT1 or NPCID.DD2DarkMageT3 => (DustID.Shadowflame, default),
		NPCID.PirateShip => (DustID.Smoke, default),
		_ => (DustID.Blood, default),
	};

	// Matter swirls in on the spot and bursts as the servant comes out.
	private void Sprouting(NPC boss, int age) {
		(int dust, Color tint) = Matter(boss.type);
		if (age < Ticks - 4) {
			Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(34f, 34f);
			Dust.NewDustPerfect(from, dust, (Projectile.Center - from) / 10f, 60, tint, 1.5f).noGravity = true;
		}
		else if (age == Ticks - 4) {
			SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.4f, Pitch = 0.4f }, Projectile.Center);
			for (int i = 0; i < 18; i++)
				Dust.NewDustPerfect(Projectile.Center, dust, Main.rand.NextVector2Circular(6f, 6f), 60, tint, 1.7f).noGravity = true;
		}
	}

	// A hand hits the floor: rock and bone thrown up, a flat wave, a jolt.
	private void Impact(int age) {
		if (age != 0) return;
		SoundEngine.PlaySound(SoundID.Item62 with { Pitch = -0.4f }, Projectile.Center);
		VfxShake.At(Projectile.Center, 11f, 0.4f, 1600f);
		new RingParticle(Projectile.Center, new Color(225, 215, 175), 12f, 260f, 24, 0f, new Vector2(1f, 0.26f)).Emit();
		new GlowParticle(Projectile.Center, Vector2.Zero, new Color(225, 215, 175), 2.2f, 14).Emit();
		for (int i = 0; i < 44; i++) {
			Vector2 up = new(Main.rand.NextFloat(-9f, 9f), -Main.rand.NextFloat(2f, 11f));
			Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-60f, 60f), 0f), i % 3 == 0 ? DustID.Smoke : DustID.Bone,
				up, 40, default, Main.rand.NextFloat(1.4f, 2.4f));
		}
	}

	// Both hands meet: a shockwave with two walls of sparks leaving sideways.
	private void Clapping(int age) {
		if (age != 0) return;
		SoundEngine.PlaySound(SoundID.Item62 with { Pitch = 0.2f }, Projectile.Center);
		SoundEngine.PlaySound(SoundID.NPCDeath2, Projectile.Center);
		VfxShake.At(Projectile.Center, 9f, 0.4f, 1600f);
		new RingParticle(Projectile.Center, Color.White, 10f, 220f, 20).Emit();
		new RingParticle(Projectile.Center, new Color(170, 110, 240), 6f, 320f, 30).Emit();
		new GlowParticle(Projectile.Center, Vector2.Zero, new Color(200, 170, 255), 2.6f, 16).Emit();
		for (int i = 0; i < 40; i++)
			new SparkParticle(Projectile.Center, new Vector2((i % 2 == 0 ? 1f : -1f) * Main.rand.NextFloat(5f, 16f), Main.rand.NextFloat(-2.5f, 2.5f)),
				new Color(225, 215, 175), 1.2f, 24, 0.92f).Emit();
	}

	// Chips and dust torn up all along a raking hand.
	private void Dragging(int age) {
		for (int i = 0; i < 3; i++)
			Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22f, 22f), i == 0 ? DustID.Smoke : DustID.Bone,
				new Vector2(Main.rand.NextFloat(-1.5f, 1.5f), -Main.rand.NextFloat(0f, 3f)), 40, default, 1.7f);
		if (age % 2 == 0) new SparkParticle(Projectile.Center, Vector2.Zero, new Color(225, 215, 175), 1.4f, 16, 1f).Emit();
	}

	// The skull's eyes burn while it rams.
	private void Glinting(NPC head) {
		for (int side = -1; side <= 1; side += 2) {
			Vector2 eye = head.Center + new Vector2(side * 16f, -4f).RotatedBy(head.rotation);
			new GlowParticle(eye, Vector2.Zero, new Color(255, 60, 40), 0.45f, 10).Emit();
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// One effect per kind of tell.
	public partial class BossTell
	{
		// Matter is drawn into the boss, a ring closes on it, and at the end it all lets go.
		private void Gather(NPC boss, int age) {
			float t = age / (float)Ticks;
			Color color = Blue ? Gel : Blood;
			float radius = Math.Max(boss.width, boss.height) * 0.5f;
			for (int i = 0; i < 2; i++) {
				Vector2 from = boss.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(radius + 40f, radius + 130f);
				Vector2 pull = (boss.Center - from) / 12f;
				if (Blue) Slime(from, pull, Main.rand.NextFloat(1.1f, 1.7f), false);
				else Flesh(from, pull, Main.rand.NextFloat(1.1f, 1.7f));
			}
			if (age % 10 == 0) new RingParticle(boss.Center, color, radius + 120f, radius * 0.6f, 18).Emit();
			if (age == Ticks - 1) {
				new RingParticle(boss.Center, color, radius * 0.6f, radius + 140f, 20).Emit();
				new RoundGlowParticle(boss.Center, Vector2.Zero, Color.White, 2f, 8).Emit();
				VfxShake.At(boss.Center, 3f, 0.3f, 900f);
				for (int i = 0; i < 16; i++) {
					Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
					if (Blue) Slime(boss.Center + dir * radius * 0.6f, dir * Main.rand.NextFloat(2f, 7f), Main.rand.NextFloat(1.4f, 2.1f), true);
					else Flesh(boss.Center + dir * radius * 0.6f, dir * Main.rand.NextFloat(2f, 8f), Main.rand.NextFloat(1.4f, 2.1f));
				}
			}
			Lighting.AddLight(boss.Center, color.ToVector3() * (0.4f + 0.8f * t));
		}

		// The dash: blood and sparks dragged off the body, a shockwave when it launches.
		private void Smear(NPC boss, int age) {
			for (int i = trail.Length - 1; i > 0; i--) {
				trail[i] = trail[i - 1];
				turn[i] = turn[i - 1];
			}
			trail[0] = boss.Center;
			turn[0] = boss.rotation;
			if (age == 0) {
				new RingParticle(boss.Center, Blood, 20f, 150f, 20).Emit();
				new RoundGlowParticle(boss.Center, Vector2.Zero, Color.White, 2.2f, 9).Emit();
				VfxShake.Directional(boss.Center, boss.velocity.SafeNormalize(Vector2.UnitX), 6f, 0.3f, 0.3f);
			}
			Vector2 back = -boss.velocity.SafeNormalize(Vector2.UnitX);
			for (int i = 0; i < 3; i++) Flesh(boss.Center + Main.rand.NextVector2Circular(24f, 24f), back * Main.rand.NextFloat(1f, 5f), Main.rand.NextFloat(1.5f, 2.4f));
			for (int i = 0; i < 2; i++)
				new SparkParticle(boss.Center + Main.rand.NextVector2Circular(20f, 20f), back * Main.rand.NextFloat(4f, 9f), i == 0 ? Color.White : Blood, 1f, 20, 0.94f).Emit();
			if (age % 2 == 0) new RibbonParticle(boss.Center, back * 2f, Blood, 12f, 22, Main.rand.NextFloat(-0.06f, 0.06f)).Emit();
			Lighting.AddLight(boss.Center, Blood.ToVector3() * 1.2f);
		}

		// A flat ring of gel running out along the ground, with a spray thrown up.
		private void Splash(NPC boss, int age) {
			if (age != 0) return;
			new RingParticle(Projectile.Center, Gel, 10f, 190f, 22, 0f, new Vector2(1f, 0.28f)).Emit();
			new RingParticle(Projectile.Center, Color.White, 6f, 110f, 14, 0f, new Vector2(1f, 0.28f)).Emit();
			VfxShake.At(Projectile.Center, 3f, 0.3f, 900f);
			for (int i = 0; i < 12; i++) {
				float side = i % 2 == 0 ? 1f : -1f;
				Slime(Projectile.Center + new Vector2(Main.rand.NextFloat(-20f, 20f) + side * 12f, -6f),
					new Vector2(side * Main.rand.NextFloat(2f, 9f), -Main.rand.NextFloat(1f, 7f)), Main.rand.NextFloat(1.4f, 2.3f), true);
			}
			for (int i = 0; i < 8; i++)
				new SparkParticle(Projectile.Center, new Vector2(Main.rand.NextFloat(-7f, 7f), -Main.rand.NextFloat(2f, 8f)), Gel, 0.9f, 22, 0.95f, 0.15f).Emit();
		}

		// Before a charge: the eye trembles, red light is pulled into its pupil and a laser locks onto the player.
		private void LockOn(NPC boss, int age) {
			Vector2 front = boss.Center + (boss.rotation + MathHelper.PiOver2).ToRotationVector2() * boss.width * 0.4f;
			Vector2 from = front + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(40f, 90f);
			new SparkParticle(from, (front - from) / 8f, Blood, 0.8f, 10, 1f).Emit();
			if (age % 6 == 0) Flesh(boss.Center + Main.rand.NextVector2Circular(30f, 30f), Main.rand.NextVector2Circular(2f, 2f), 1.4f);
			if (age == Ticks - 1) new RoundGlowParticle(front, Vector2.Zero, Color.White, 1.8f, 8).Emit();
		}

		// Before the tear chase: blood wells and drips from under the eye while it throbs like a heartbeat.
		private void Weep(NPC boss, int age) {
			if (age % 3 == 0) {
				Dust drip = Dust.NewDustPerfect(boss.Center + new Vector2(Main.rand.NextFloat(-30f, 30f), boss.height * 0.3f), DustID.Blood,
					new Vector2(0f, Main.rand.NextFloat(1f, 3f)), 0, default, Main.rand.NextFloat(1.3f, 2f));
				drip.noGravity = false;
			}
			if (age % 15 == 0) new RingParticle(boss.Center, Blood, boss.width * 0.5f, boss.width * 0.9f, 12).Emit();
		}

		// Before calling servants: the eye spins faster and faster, flinging blood, and the servants
		// come out of a burst of blood where they appear.
		private void Summon(NPC boss, int age) {
			float t = age / (float)Ticks;
			boss.rotation += 0.15f + t * 0.5f;
			if (Main.rand.NextBool(2)) {
				Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
				Flesh(boss.Center + dir * boss.width * 0.4f, dir.RotatedBy(1.2f) * Main.rand.NextFloat(2f, 5f), Main.rand.NextFloat(1.2f, 1.8f));
			}
			if (age != Ticks - 1) return;
			for (int i = 0; i < 4; i++) {
				Vector2 at = boss.Center + (i * MathHelper.PiOver2 + MathHelper.PiOver4).ToRotationVector2() * 90f;
				for (int k = 0; k < 12; k++) Flesh(at, Main.rand.NextVector2Circular(4f, 4f), Main.rand.NextFloat(1.3f, 2f));
			}
		}
	}
}

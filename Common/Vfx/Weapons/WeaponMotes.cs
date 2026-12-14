using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Weapons;

internal static partial class WeaponVfx
{
	private static void Emit(Mote kind, Vector2 pos, Vector2 velocity, Color color, float scale, int life, float gravity = 0f) {
		switch (kind) {
			case Mote.Glow: new GlowParticle(pos, velocity, color, scale, life, 0.93f, gravity).Emit(); break;
			case Mote.Spark: new SparkParticle(pos, velocity, color, scale, life, 0.9f, gravity).Emit(); break;
			case Mote.Shard: new ShardParticle(pos, velocity, color, scale, life, 0.93f, gravity).Emit(); break;
			case Mote.Smoke:
				new SmokeParticle(pos, velocity, color, scale * 0.45f, scale * 1.2f, life + 6, 0.92f, gravity, additive: true).Emit();
				break;
			case Mote.Ribbon:
				new RibbonParticle(pos, velocity, color, scale * 6f, life, Main.rand.NextBool() ? 0.12f : -0.12f).Emit();
				break;
			case Mote.Bubble:
				new RingParticle(pos, color, 2f, scale * 9f, life) { Velocity = velocity }.Emit();
				break;
		}
	}

	private static Color Pick(WeaponLook look, int i) => i % 2 == 0 ? look.Primary : look.Secondary;

	// Faint motes shed along a blade or a projectile's path.
	public static void Shed(WeaponLook look, Vector2 pos, Vector2 velocity) =>
		Emit(look.Mote, pos + Main.rand.NextVector2Circular(5f, 5f), velocity + Main.rand.NextVector2Circular(0.6f, 0.6f),
			Pick(look, Main.rand.Next(2)), 0.65f, 14);

	public static void Impact(WeaponLook look, Vector2 pos) {
		if (Main.dedServ) return;
		Color a = look.Primary, b = look.Secondary;
		ImpactVfx.Hit(pos, a, b);
		switch (look.Hit) {
			case Hit.Burst:
				for (int i = 0; i < 8; i++)
					Emit(look.Mote, pos, (i * MathHelper.PiOver4).ToRotationVector2() * 3.6f, Pick(look, i), 1f, 16);
				break;
			case Hit.Cross:
				for (int i = 0; i < 4; i++) {
					Vector2 dir = (MathHelper.PiOver4 + i * MathHelper.PiOver2).ToRotationVector2();
					new SparkParticle(pos, dir * 6f, Color.White, 1.3f, 10, 0.82f).Emit();
					Emit(look.Mote, pos + dir * 6f, dir * 2.4f, Pick(look, i), 0.9f, 16);
				}
				break;
			case Hit.Ring:
				new RingParticle(pos, a, 4f, 36f, 16).Emit();
				new RingParticle(pos, b, 2f, 22f, 20).Emit();
				for (int i = 0; i < 3; i++) Emit(look.Mote, pos, Main.rand.NextVector2CircularEdge(2.5f, 2.5f), a, 0.8f, 14);
				break;
			case Hit.Implode:
				new RingParticle(pos, a, 38f, 3f, 14, darkCore: true).Emit();
				for (int i = 0; i < 8; i++) {
					Vector2 off = (i * MathHelper.PiOver4).ToRotationVector2() * 30f;
					Emit(look.Mote, pos + off, -off * 0.14f, Pick(look, i), 0.85f, 13);
				}
				break;
			case Hit.Rise:
				for (int i = 0; i < 7; i++)
					Emit(look.Mote, pos + new Vector2((i - 3) * 5f, 4f), new Vector2((i - 3) * 0.25f, -Main.rand.NextFloat(1.6f, 3.6f)),
						Pick(look, i), 0.9f, 24);
				break;
			case Hit.Fall:
				for (int i = 0; i < 7; i++)
					Emit(look.Mote, pos, new Vector2(Main.rand.NextFloat(-3f, 3f), -Main.rand.NextFloat(1.5f, 4f)), Pick(look, i), 0.9f, 28, 0.24f);
				break;
			case Hit.Splash:
				new RingParticle(pos, b, 4f, 30f, 12, aspect: new Vector2(1.5f, 0.45f)).Emit();
				for (int i = 0; i < 9; i++)
					Emit(look.Mote, pos, new Vector2((i - 4) * 0.8f, -Main.rand.NextFloat(2.5f, 5f)), Pick(look, i), 0.75f, 20, 0.32f);
				break;
			case Hit.Cloud:
				for (int i = 0; i < 6; i++)
					new SmokeParticle(pos + Main.rand.NextVector2Circular(14f, 14f), Main.rand.NextVector2Circular(1f, 1f),
						Pick(look, i), 0.5f, 1.6f, 28, 0.93f, -0.02f, additive: true).Emit();
				for (int i = 0; i < 3; i++) Emit(look.Mote, pos, Main.rand.NextVector2CircularEdge(2f, 2f), a, 0.8f, 18);
				break;
			case Hit.Fork:
				float start = Main.rand.NextFloat(MathHelper.TwoPi);
				for (int branch = 0; branch < 3; branch++) {
					Vector2 dir = (start + branch * MathHelper.TwoPi / 3f).ToRotationVector2();
					for (int i = 1; i <= 3; i++)
						Emit(look.Mote, pos + dir * i * 8f + Main.rand.NextVector2Circular(5f, 5f), dir * (1f + i), Pick(look, i), 0.8f, 11);
				}
				break;
			case Hit.Pillar:
				new RingParticle(pos, a, 28f, 6f, 14, aspect: new Vector2(1.6f, 0.4f)).Emit();
				for (int i = 0; i < 7; i++)
					Emit(look.Mote, pos + new Vector2(Main.rand.NextFloat(-5f, 5f), 0f), new Vector2(0f, -2f - i * 1.1f), Pick(look, i), 1f, 16);
				break;
			case Hit.Bloom:
				new RingParticle(pos, b, 6f, 30f, 18).Emit();
				for (int i = 0; i < 6; i++) {
					Vector2 dir = (i * MathHelper.TwoPi / 6f).ToRotationVector2();
					Emit(look.Mote, pos + dir * 9f, dir.RotatedBy(1.1f) * 2.8f, Pick(look, i), 1f, 22);
				}
				break;
		}
	}
}

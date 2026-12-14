using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// How each spell of the crystal looks in the world: the cast, its way to the target and the landing.
internal static class EterniaSpellFx
{
	internal static void Flare(Vector2 at, Color tint) {
		new RingParticle(at, tint, 10f, 170f, 32).Emit();
		for (int i = 0; i < 36; i++) {
			Vector2 dir = (i * MathHelper.TwoPi / 36f).ToRotationVector2();
			new SparkParticle(at + dir * 18f, dir * Main.rand.NextFloat(3f, 8f), tint, 1.1f, 30, 0.93f).Emit();
		}
		VfxShake.Cue(at);
	}

	// Called every tick while the spell is on its way; age runs from 0 to life.
	internal static void Travel(EventRequest spell, Vector2 at, int age, int life, Color tint) {
		switch (spell) {
			case EventRequest.Stars: {
				Vector2 star = Fall(at, age, life);
				new RibbonParticle(star, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -2f), tint, 10f, 18).Emit();
				new SparkParticle(star + Main.rand.NextVector2Circular(6f, 6f), new Vector2(0f, 2f), tint, 1.2f, 18, 0.92f).Emit();
				Lighting.AddLight(star, tint.ToVector3() * 0.7f);
				break;
			}
			case EventRequest.Purge: {
				// Everything nearby is pulled into the creature before it breaks.
				float radius = 90f * (1f - age / (float)life) + 6f;
				for (int i = 0; i < 4; i++) {
					Vector2 from = (age * 0.35f + i * MathHelper.PiOver2).ToRotationVector2() * radius;
					new SparkParticle(at + from, -from * 0.08f, tint, 1.2f, 14, 0.95f).Emit();
				}
				break;
			}
			case EventRequest.Mend: {
				// Two strands of light climbing the crystal.
				for (int side = -1; side <= 1; side += 2) {
					Vector2 strand = new(MathF.Sin(age * 0.3f) * 36f * side, 40f - age * 2.4f);
					new SparkParticle(at + strand, new Vector2(0f, -0.8f), tint, 1.2f, 30, 0.97f).Emit();
				}
				break;
			}
			case EventRequest.Fury:
				for (int i = 0; i < 3; i++)
					new SparkParticle(at + new Vector2(Main.rand.NextFloat(-30f, 30f), 30f), new Vector2(0f, -Main.rand.NextFloat(2f, 6f)),
						Color.Lerp(tint, new Color(255, 220, 90), Main.rand.NextFloat()), 1.3f, 26, 0.95f).Emit();
				break;
			case EventRequest.Aegis: {
				Vector2 dome = (MathHelper.Pi + MathHelper.Pi * age / life).ToRotationVector2();
				new SparkParticle(at + Dome(dome), Vector2.Zero, tint, 1.3f, 30, 1f).Emit();
				new SparkParticle(at + Dome(new Vector2(-dome.X, dome.Y)), Vector2.Zero, tint, 1.3f, 30, 1f).Emit();
				break;
			}
			default:
				if (age % 4 == 0)
					new SparkParticle(at + Main.rand.NextVector2CircularEdge(34f, 34f), Vector2.Zero, tint, 1.1f, 26, 1f).Emit();
				break;
		}
	}

	internal static void Land(EventRequest spell, Vector2 at, Color tint) {
		bool heavy = spell is EventRequest.Stars or EventRequest.Purge;
		new RingParticle(at, tint, 6f, heavy ? 90f : 56f, 22).Emit();
		for (int i = 0; i < (heavy ? 18 : 10); i++)
			new SparkParticle(at, Main.rand.NextVector2Circular(7f, 7f), tint, 1.1f, 28, 0.92f).Emit();
		if (spell == EventRequest.Stasis)
			for (int i = 0; i < 6; i++)
				new ShardParticle(at, Main.rand.NextVector2Circular(3f, 3f), tint, 0.9f, 32).Emit();
		if (spell == EventRequest.Purge)
			for (int i = 0; i < 6; i++)
				new SmokeParticle(at, Main.rand.NextVector2Circular(2f, 2f), new Color(110, 60, 160), 0.5f, 1.4f, 40).Emit();
		if (heavy) VfxShake.Cue(at);
	}

	internal static Vector2 Fall(Vector2 target, int age, int life) => target - new Vector2(0f, 480f * (1f - age / (float)life));

	// A point of the shield around the crystal for a direction in its upper half.
	internal static Vector2 Dome(Vector2 direction) => direction * new Vector2(70f, 86f);
}

using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// The mod's own accents, built from vanilla sprites and the generic effect sheets: a punch on every weapon hit and a staged blast for boss moments.
public static class ImpactVfx
{
	private static ulong lastHit;

	// A small, still accent on every weapon hit: one of six looks, chosen at random so a rapid weapon does not repeat
	// itself. Nothing spins; rotations stay on 45 degree steps. Rapid-fire weapons get one every third tick.
	public static void Hit(Vector2 at, Color primary, Color secondary, float power = 1f, Vector2? direction = null) {
		if (Main.dedServ || Main.GameUpdateCount - lastHit < 3 && power <= 1f) return;
		lastHit = Main.GameUpdateCount;
		float angle = MathF.Round((direction ?? Main.rand.NextVector2Unit()).ToRotation() / MathHelper.PiOver4) * MathHelper.PiOver4;
		Color pale = Color.Lerp(primary, Color.White, 0.5f);
		switch (Main.rand.Next(6)) {
			case 0: // a tick: one small round flash
				new RoundGlowParticle(at, Vector2.Zero, pale, 0.5f * power, 9).Emit();
				break;
			case 1: // a ring that barely opens
				new SpriteParticle(at, Vector2.Zero, VanillaVfx.Ring, secondary, 0.06f * power, 0.28f * power, 12).Emit();
				break;
			case 2: // a short slash across the blow
				new SpriteParticle(at, Vector2.Zero, VanillaVfx.Slash, pale, 0.12f * power, 0.26f * power, 10, angle + MathHelper.PiOver2).Emit();
				break;
			case 3:
				VfxSheet.Sparks.Play(at, pale, 16);
				break;
			case 4:
				VfxSheet.Pop.Play(at, secondary, 12);
				break;
			default: // a small round flash
				new RoundGlowParticle(at, Vector2.Zero, primary, 0.6f * power, 10).Emit();
				break;
		}
	}

	// Where an attack lands or starts: a ring and three tongues of flame rising from the point.
	public static void Burst(Vector2 at, Color color, float size = 1f) {
		if (Main.dedServ) return;
		VfxSheet.Swirl.Play(at, color, 22);
		new SpriteParticle(at, Vector2.Zero, VanillaVfx.Ring, color, 0.15f * size, 0.8f * size, 16).Emit();
		for (int i = -1; i <= 1; i++)
			new SpriteParticle(at + new Vector2(i * 10f * size, 0f), new Vector2(i * 0.6f, -2.2f), VanillaVfx.Flame_, color,
				0.25f * size, 0.55f * size, 22, 0f, 0f, 0.94f, additive: false).Emit();
	}

	// A boss moment (entrance, phase change, death): a short round flash, two rings and eight claws that fly outward.
	public static void Drama(Vector2 center, Color color, float size = 1f) {
		if (Main.dedServ) return;
		new RoundGlowParticle(center, Vector2.Zero, Color.White, 1.6f * size, 10).Emit(600f);
		new SpriteParticle(center, Vector2.Zero, VanillaVfx.Ring, color, 0.3f * size, 3.6f * size, 32).Emit(600f);
		new SpriteParticle(center, Vector2.Zero, VanillaVfx.ThinRing, Color.White, 0.2f * size, 5.2f * size, 40).Emit(600f);
		for (int i = 0; i < 8; i++) {
			Vector2 direction = (i * MathHelper.PiOver4).ToRotationVector2();
			new SpriteParticle(center + direction * 30f * size, direction * 6f * size, VanillaVfx.Claw, Color.Lerp(color, Color.White, 0.3f),
				0.6f * size, 1.3f * size, 30, direction.ToRotation() + MathHelper.PiOver2, 0f, 0.93f).Emit(600f);
		}
	}
}

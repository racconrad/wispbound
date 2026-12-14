using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Weapons;

internal static partial class WeaponVfx
{
	public static void Use(WeaponLook look, Player player, Vector2 aim) {
		if (Main.dedServ) return;
		Vector2 center = player.MountedCenter, muzzle = center + aim * 34f;
		float angle = aim.ToRotation();
		int side = aim.X >= 0f ? 1 : -1;
		Color a = look.Primary, b = look.Secondary;
		switch (look.Cast) {
			case Cast.Arc: Sweep(look, center, angle, side, 48f, 7, 0f); break;
			case Cast.Cleave:
				Sweep(look, center, angle, side, 60f, 9, 0f);
				new RingParticle(center + aim * 54f, b, 6f, 30f, 14, aspect: new Vector2(1.5f, 0.4f)).Emit();
				break;
			case Cast.Twin:
				Sweep(look, center, angle, side, 38f, 5, 0f);
				Sweep(look, center, angle, -side, 56f, 5, 0.15f);
				break;
			case Cast.Stab:
				for (int i = 0; i < 5; i++)
					Emit(look.Mote, center + aim * (18f + i * 11f), aim * (1.5f + i * 0.9f), Pick(look, i), 1f - i * 0.1f, 10);
				break;
			case Cast.Fan:
				for (int i = 0; i < 7; i++)
					Emit(look.Mote, muzzle, aim.RotatedBy((i - 3) * 0.17f) * 4.5f, Pick(look, i), 0.75f, 12);
				break;
			case Cast.Flash:
				new GlowParticle(muzzle, aim, a, 1.5f, 8).Emit();
				for (int i = -1; i <= 1; i++) Emit(look.Mote, muzzle, aim.RotatedBy(i * 0.35f) * 5f, b, 0.85f, 10);
				break;
			case Cast.Gather:
				for (int i = 0; i < 8; i++) {
					Vector2 off = (i * MathHelper.PiOver4 + angle).ToRotationVector2() * 28f;
					Emit(look.Mote, muzzle + off, -off * 0.12f, Pick(look, i), 0.75f, 12);
				}
				break;
			case Cast.Halo:
				new RingParticle(muzzle, a, 5f, 28f, 16).Emit();
				for (int i = 0; i < 4; i++)
					Emit(look.Mote, muzzle, (i * MathHelper.PiOver2 + angle).ToRotationVector2() * 2.2f, b, 0.8f, 16);
				break;
			case Cast.Column:
				for (int i = 0; i < 6; i++)
					Emit(look.Mote, player.Bottom + new Vector2((i % 2 == 0 ? -1 : 1) * 16f, -i * 7f), new Vector2(0f, -2.4f),
						Pick(look, i), 0.85f, 20);
				break;
			case Cast.Notes:
				for (int i = 0; i < 4; i++)
					new RibbonParticle(muzzle, new Vector2(side * (1f + i * 0.6f), -2.8f + i * 0.5f), Pick(look, i), 5f, 24,
						i % 2 == 0 ? 0.14f : -0.14f).Emit();
				Emit(look.Mote, muzzle, -Vector2.UnitY * 1.5f, a, 1f, 18);
				break;
			case Cast.Puff:
				for (int i = 0; i < 4; i++)
					new SmokeParticle(muzzle, aim * (1f + i * 0.7f) + Main.rand.NextVector2Circular(0.6f, 0.6f), Pick(look, i),
						0.35f, 1.1f, 22, 0.9f, -0.02f, additive: true).Emit();
				Emit(look.Mote, muzzle, aim * 4f, a, 0.9f, 12);
				break;
			case Cast.Orbit:
				for (int i = 0; i < 8; i++) {
					Vector2 dir = (i * MathHelper.PiOver4).ToRotationVector2();
					Emit(look.Mote, center + dir * 34f, dir.RotatedBy(MathHelper.PiOver2) * 2.4f, Pick(look, i), 0.9f, 18);
				}
				break;
			case Cast.Sigil:
				new RingParticle(player.Bottom, a, 42f, 14f, 22, aspect: new Vector2(1.6f, 0.38f)).Emit();
				for (int i = -2; i <= 2; i++)
					Emit(look.Mote, player.Bottom + new Vector2(i * 13f, 0f), new Vector2(0f, -1.8f), b, 0.8f, 18);
				break;
			case Cast.Drip:
				for (int i = 0; i < 6; i++)
					Emit(look.Mote, muzzle + new Vector2((i - 3) * 4f, -6f), new Vector2(aim.X * 1.5f, Main.rand.NextFloat(0.5f, 2f)),
						Pick(look, i), 0.75f, 20, 0.2f);
				break;
		}
	}

	// A crescent of motes travelling the way the blade does.
	private static void Sweep(WeaponLook look, Vector2 center, float angle, int side, float reach, int count, float offset) {
		for (int i = 0; i < count; i++) {
			float a = angle + side * (MathHelper.Lerp(-1.5f, 1.1f, i / (count - 1f)) + offset);
			Emit(look.Mote, center + a.ToRotationVector2() * reach, (a + side * MathHelper.PiOver2).ToRotationVector2() * 2.6f,
				Pick(look, i), 0.75f + 0.05f * i, 12);
		}
	}
}

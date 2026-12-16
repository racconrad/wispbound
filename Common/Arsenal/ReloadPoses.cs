using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;

namespace Wispbound.Common.Arsenal;

// How each family is reloaded. Angles and offsets are written for a wielder facing right; t runs from 0 to 1.
internal static class ReloadPoses
{
	public static void Draw(ref PlayerDrawSet drawInfo, ArmKind kind, float t) {
		Player player = drawInfo.drawPlayer;
		Texture2D weapon = PoseSprites.Item(player.HeldItem.type);
		Texture2D ammo = PoseSprites.Ammo(player) is int type ? PoseSprites.Item(type) : null;
		Vector2 at = new(12f, 6f);
		float rotation = 0f;
		switch (kind) {
			case ArmKind.Gun or ArmKind.Auto:
				// Muzzle down, the old load drops, the new one comes up, and the weapon snaps level.
				rotation = 0.6f * Math.Min(1f, (1f - t) / 0.15f);
				if (kind == ArmKind.Auto && t > 0.85f) at.X += MathF.Sin(t * 90f) * 2f;
				PoseSprites.Add(ref drawInfo, weapon, at, rotation);
				if (ammo == null) break;
				if (t < 0.4f) PoseSprites.Add(ref drawInfo, ammo, at + new Vector2(0f, 6f + 60f * t), t * 6f);
				else if (t is > 0.45f and < 0.85f) PoseSprites.Add(ref drawInfo, ammo, at + new Vector2(0f, 30f - 60f * (t - 0.45f)), 0f);
				break;
			case ArmKind.Shotgun:
				// Six shells fed one by one, then the pump.
				rotation = -0.3f;
				if (t > 0.85f) at.X -= MathF.Sin((t - 0.85f) / 0.15f * MathHelper.Pi) * 7f;
				PoseSprites.Add(ref drawInfo, weapon, at, rotation);
				if (ammo != null && t <= 0.85f)
					PoseSprites.Add(ref drawInfo, ammo, Vector2.Lerp(new Vector2(-6f, 16f), at + new Vector2(0f, 4f), t / 0.85f * 6f % 1f), -1.2f);
				break;
			case ArmKind.Repeater:
				// Cranked three times.
				float crank = MathF.Sin(t * MathHelper.TwoPi * 3f);
				PoseSprites.Add(ref drawInfo, weapon, at + new Vector2(crank * 3f, 0f), 0.3f + 0.3f * crank);
				if (ammo != null) PoseSprites.Add(ref drawInfo, ammo, at + new Vector2(0f, -18f + 14f * (t * 3f % 1f)), -MathHelper.PiOver2);
				break;
			case ArmKind.Bow:
				// Arrows drawn one at a time from behind the shoulder and laid on the string.
				PoseSprites.Add(ref drawInfo, weapon, new Vector2(14f, 0f), 0f);
				if (ammo == null) break;
				float pull = t * 4f % 1f;
				PoseSprites.Add(ref drawInfo, ammo, Vector2.Lerp(new Vector2(-12f, -20f), new Vector2(10f, 0f), pull), -MathHelper.PiOver2 * pull);
				break;
			case ArmKind.Launcher:
				// Tipped over the shoulder while the rocket slides in from behind.
				at = new Vector2(6f, -8f);
				if (t > 0.85f) at.Y += MathF.Sin((t - 0.85f) / 0.15f * MathHelper.Pi) * 5f;
				if (ammo != null && t is > 0.15f and < 0.75f)
					PoseSprites.Add(ref drawInfo, ammo, Vector2.Lerp(new Vector2(-38f, 4f), new Vector2(-8f, -5f), (t - 0.15f) / 0.6f), -0.35f);
				PoseSprites.Add(ref drawInfo, weapon, at, -0.35f);
				break;
			case ArmKind.Flamer:
				// The tank is shaken while fuel goes up into it.
				PoseSprites.Add(ref drawInfo, weapon, at, 0.3f + MathF.Sin(t * 70f) * 0.1f);
				if (ammo != null) PoseSprites.Add(ref drawInfo, ammo, at + new Vector2(0f, 24f - 18f * (t * 3f % 1f)), 0f);
				break;
			default:
				PoseSprites.Add(ref drawInfo, weapon, at, 0.6f + 0.2f * MathF.Sin(t * MathHelper.TwoPi * 4f));
				break;
		}
	}
}

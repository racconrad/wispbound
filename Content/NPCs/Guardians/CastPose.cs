using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.NPCs.Guardians;

// The caster's own body is the warning. While she charges she trembles and fills with light (anticipation);
// when the attack leaves she is pushed back against the shot and springs back. Her sprite is never stretched.
internal readonly record struct CastPose(Vector2 Offset, float Flash)
{
	// charge and recoil both run 0..1; aim is the direction the attack left in.
	public static CastPose Of(float charge, float recoil, Vector2 aim) {
		if (recoil > 0f) {
			float r = recoil * recoil;
			return new CastPose(-aim * 10f * r, 0.6f * r);
		}
		float c = charge * charge;
		return new CastPose(Main.rand.NextVector2Circular(1f, 1f) * 3f * c, 0.45f * c);
	}
}

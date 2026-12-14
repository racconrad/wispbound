using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Guardians;

public partial class ThresholdHaloRing
{
	public override bool PreDraw(ref Color lightColor) {
		if (Projectile.ai[1] == 1f) return false;
		SpriteBatch batch = Main.spriteBatch;
		Vector2 center = Projectile.Center - Main.screenPosition;
		float time = (float)Main.GameUpdateCount * 0.02f;
		Color light = Light.Color;

		VfxTextures.Bloom(batch, center, light, 52f, 0.28f);
		// Two counter-turning rings of light, tilted against each other, studded with runes.
		for (int ring = 0; ring < 2; ring++) {
			float tilt = ring == 0 ? 0.35f : -0.35f, spin = time * (ring == 0 ? 1f : -1.4f);
			Vector2 previous = Point(center, tilt, spin);
			for (int i = 1; i <= 28; i++) {
				float angle = spin + i * MathHelper.TwoPi / 28f;
				Vector2 next = Point(center, tilt, angle);
				VfxArt.Line(batch, previous, next, light, 2f, 0.25f + 0.45f * (0.5f + 0.5f * MathF.Sin(angle)));
				if (i % 7 == 0) VfxArt.Mote(batch, next, Color.White, time * 3f, 5f, 1.5f, 0.85f);
				previous = next;
			}
		}
		Vector2 crown = center + new Vector2(0f, -34f + MathF.Sin(time * 3f) * 2f);
		VfxTextures.Bloom(batch, crown, light, 18f, 0.7f);
		for (int i = 0; i < 5; i++)
			VfxArt.Flare(batch, crown, Color.Lerp(light, Color.White, 0.5f), -MathHelper.PiOver2 + (i - 2) * 0.45f,
				new Vector2(22f - Math.Abs(i - 2) * 5f, 6f), 0.8f);
		return false;
	}

	private static Vector2 Point(Vector2 center, float tilt, float angle) =>
		center + new Vector2(MathF.Cos(angle) * 46f, MathF.Sin(angle) * 17f).RotatedBy(tilt);
}

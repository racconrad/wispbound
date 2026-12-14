using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Storm;

public partial class RaijuMinion
{
	private static readonly Color Bolt = new(253, 188, 6);
	private static readonly Color Core = new(255, 244, 118);
	private static readonly Color Arc = new(107, 210, 252);

	private void Spark() {
		for (int i = Main.GameUpdateCount % 2 == 0 ? Form : Form / 2; i > 0; i--)
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center + Main.rand.NextVector2Circular(16f, 12f),
				Main.rand.NextVector2Circular(2f, 2f), Main.rand.NextBool() ? Core : Arc, 20, 0f);
	}

	// A broken bolt along the path just leapt.
	public override bool PreDraw(ref Color lightColor) {
		if (State != Leap) return true;
		Vector2 half = Projectile.Size * 0.5f;
		Vector2 from = Projectile.Center;
		for (int i = 0; i < Projectile.oldPos.Length; i++) {
			if (Projectile.oldPos[i] == Vector2.Zero) break;
			float fade = 1f - i / (float)Projectile.oldPos.Length;
			// Steady for a few ticks so it reads as a bolt and not as noise.
			float jag = MathF.Sin(i * 12.9f + Main.GameUpdateCount / 3 * 4.7f) * 9f;
			Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			Vector2 to = Projectile.oldPos[i] + half + side * jag;
			PixelShapes.Line(Main.spriteBatch, from + side * 2f, to + side * 2f, Bolt * fade);
			PixelShapes.Line(Main.spriteBatch, from - side * 2f, to - side * 2f, Arc * fade);
			PixelShapes.Line(Main.spriteBatch, from, to, Core * fade);
			if (Form >= 3) {
				PixelShapes.Line(Main.spriteBatch, from + side * 4f, to + side * 4f, Arc * fade);
				PixelShapes.Line(Main.spriteBatch, from - side * 4f, to - side * 4f, Bolt * fade);
			}
			from = to;
		}
		return true;
	}

	// One orb circles the raiju for each level.
	public override void PostDraw(Color lightColor) {
		for (int i = 0; i < Form; i++) {
			float angle = Main.GameUpdateCount * 0.07f + i * MathHelper.TwoPi / Form;
			Vector2 at = Projectile.Center + new Vector2(MathF.Cos(angle) * 34f, MathF.Sin(angle) * 20f);
			PixelShapes.Disc(Main.spriteBatch, at, 5f, Arc);
			PixelShapes.Disc(Main.spriteBatch, at, 2f, Core);
		}
	}
}

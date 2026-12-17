using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A ring that spreads from the bell and eases out, with one gap to slip through. ai0: extra warning ticks; ai1: where the
// gap is; ai2: ticks the ring takes to spread. The gap keeps the same width in pixels at any radius.
public class BellToll : BossTrick
{
	private const float From = 110f, To = 560f, GapWidth = 90f;
	protected override int Warn => 24 + (int)Projectile.ai[0];
	protected override int Life => 600;
	public override string Texture => "Terraria/Images/Projectile_0";

	private int Reach => Math.Max(1, (int)Projectile.ai[2]);

	private float Radius {
		get {
			float left = 1f - MathHelper.Clamp((Age - Warn) / (float)Reach, 0f, 1f);
			return MathHelper.Lerp(From, To, 1f - left * left);
		}
	}

	private bool InGap(Vector2 point, float radius) =>
		Math.Abs(MathHelper.WrapAngle((point - Projectile.Center).ToRotation() - Projectile.ai[1])) < GapWidth / radius;

	protected override void Move() {
		if (Age > Warn + Reach + 6) Projectile.Kill();
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 centre = targetHitbox.Center.ToVector2();
		float radius = Radius;
		return Math.Abs(centre.Distance(Projectile.Center) - radius) < 20f && !InGap(centre, radius);
	}

	public override bool PreDraw(ref Color lightColor) {
		float radius = Radius;
		for (float a = 0f; a < MathHelper.TwoPi; a += 20f / radius) {
			Vector2 at = Projectile.Center + a.ToRotationVector2() * radius;
			if (!InGap(at, radius)) VfxTextures.Bloom(Main.spriteBatch, at - Main.screenPosition, new Color(235, 235, 255), 9f, Age < Warn ? 0.35f : 0.9f);
		}
		return false;
	}
}

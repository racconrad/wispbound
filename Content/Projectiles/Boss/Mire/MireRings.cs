using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Mire;

// A ring that shrinks around its centre with one gap to slip through. ai0: extra warning ticks; ai1: where the gap is.
public abstract class ContractingRing : BossTrick
{
	private const int Shrink = 60;
	protected abstract float From { get; }
	protected abstract float To { get; }
	protected abstract float Gap { get; }
	protected abstract Color Glow { get; }
	// Radians per tick the gap turns around the ring.
	protected virtual float Spin => 0f;
	protected override int Warn => 40 + (int)Projectile.ai[0];
	protected override int Life => Warn + Shrink + 6;
	public override string Texture => "Terraria/Images/Projectile_0";

	private float Radius => MathHelper.Lerp(From, To, MathHelper.Clamp((Age - Warn) / (float)Shrink, 0f, 1f));

	protected override void Move() { }

	private float GapAt => Projectile.ai[1] + Spin * Age;

	private bool InGap(Vector2 point) =>
		Math.Abs(MathHelper.WrapAngle((point - Projectile.Center).ToRotation() - GapAt)) < Gap;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 centre = targetHitbox.Center.ToVector2();
		return Math.Abs(centre.Distance(Projectile.Center) - Radius) < 20f && !InGap(centre);
	}

	public override bool PreDraw(ref Color lightColor) {
		float radius = Radius, step = 20f / radius;
		for (float a = 0f; a < MathHelper.TwoPi; a += step) {
			Vector2 at = Projectile.Center + a.ToRotationVector2() * radius;
			if (InGap(at)) continue;
			VfxTextures.Bloom(Main.spriteBatch, at - Main.screenPosition, Glow, 9f, Age < Warn ? 0.35f : 0.9f);
		}
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center + GapAt.ToRotationVector2() * radius - Main.screenPosition, Color.White, 16f, 0.7f);
		return false;
	}
}

// Gauntlet arm: roots close in on the player, leaving one way out.
public class RootCage : ContractingRing
{
	protected override float From => 210f;
	protected override float To => 70f;
	protected override float Gap => 0.6f;
	protected override Color Glow => new(255, 190, 60);
}

// Bell arm: two rings, the second tolling a little later with its gap on the far side, the two gaps turning opposite ways.
public class BellRing : ContractingRing
{
	protected override float Spin => 0.018f;
	protected override float From => 400f;
	protected override float To => 130f;
	protected override float Gap => 0.45f;
	protected override Color Glow => new(235, 235, 255);
}

public class BellRingBack : BellRing
{
	protected override float Spin => -0.018f;
}

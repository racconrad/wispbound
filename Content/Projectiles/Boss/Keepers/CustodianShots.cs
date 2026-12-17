using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Boss.Mire;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// An iron ball that falls, bounces twice and is gone. ai0: bounces so far.
public class IronLink : BossTrick
{
	protected override int Warn => 20;
	protected override int Life => 240;
	public override string Texture => "Terraria/Images/Item_" + ItemID.BallOHurt;

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.tileCollide = true;
	}

	protected override void Move() {
		Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 16f);
		Projectile.rotation += 0.15f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (++Projectile.ai[0] > 2f) return true;
		Projectile.velocity.Y = -9f;
		return false;
	}
}

// A ring that tightens around the player; the gap is the way out.
public class Shackle : ContractingRing
{
	protected override float From => 190f;
	protected override float To => 60f;
	protected override float Gap => 0.6f;
	protected override Color Glow => new(150, 170, 220);
}

// A prisoner rises from a mark on the floor and drifts after the player. Both are harmless until it has risen.
public class Prisoner : BossTrick
{
	protected override int Warn => 40;
	protected override int Life => 320;
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CursedFlameHostile;

	protected override void Move() {
		if (Age < Warn) {
			Projectile.velocity = Vector2.Zero;
			return;
		}
		Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
		Projectile.velocity = (Projectile.velocity * 30f + (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 2.2f) / 31f;
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Warn) VfxArt.Ring(Main.spriteBatch, Projectile.Center - Main.screenPosition, new Color(150, 170, 220), 0f, 24f * Age / Warn, 0.6f);
		return base.PreDraw(ref lightColor);
	}
}

public class Rubble : BossTrick
{
	protected override int Warn => 6;
	protected override int Life => 160;
	public override string Texture => "Terraria/Images/Item_" + ItemID.StoneBlock;

	protected override void Move() {
		Projectile.velocity.Y += 0.35f;
		Projectile.rotation += 0.2f;
	}
}

// A length of broken chain circling the Custodian (ai0: who). ai1 is the radius; its sign is the direction.
public class ChainArc : BossTrick
{
	private const float Span = 1.5f;
	protected override int Warn => 30;
	protected override int Life => 320;
	public override string Texture => "Terraria/Images/Projectile_0";

	private float Radius => Math.Abs(Projectile.ai[1]);
	private float Angle => Age * (Projectile.ai[1] > 0f ? 0.035f : -0.025f);

	protected override void Move() {
		NPC owner = Main.npc[(int)Projectile.ai[0]];
		if (!owner.active) Projectile.Kill();
		else Projectile.Center = owner.Center;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 offset = targetHitbox.Center.ToVector2() - Projectile.Center;
		return Math.Abs(offset.Length() - Radius) < 24f && Math.Abs(MathHelper.WrapAngle(offset.ToRotation() - Angle)) < Span / 2f;
	}

	public override bool PreDraw(ref Color lightColor) {
		for (float a = -Span / 2f; a <= Span / 2f; a += 22f / Radius)
			VfxTextures.Bloom(Main.spriteBatch, Projectile.Center + (Angle + a).ToRotationVector2() * Radius - Main.screenPosition, new Color(150, 170, 220), 10f, Age < Warn ? 0.35f : 0.9f);
		return false;
	}
}

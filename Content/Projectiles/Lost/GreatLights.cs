using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Projectiles.Lost;

// A wave of pure light from a sword. ai[0]: gold, which is also the large one.
public class LightCrescentProj : MoonDrawn
{
	private const int Life = 40;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 56;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Life;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		if (Projectile.ai[0] > 0f && Projectile.timeLeft == Life) Projectile.Resize(96, 96);
		Projectile.velocity *= 0.97f;
		Projectile.rotation = Projectile.velocity.ToRotation();
		Light.Trail(Projectile, Light.Of(Projectile.ai[0]));
	}

	public override bool PreDraw(ref Color lightColor) {
		float fade = Math.Min(1f, Projectile.timeLeft / 14f), size = Projectile.width * 0.75f;
		Vector2 heart = Projectile.Center - Projectile.rotation.ToRotationVector2() * size * 0.6f;
		MoonPixels.Crescent(Main.spriteBatch, heart, Projectile.rotation, size, size * 0.28f * fade, Light.Blue * fade, 2.4f);
		MoonPixels.Crescent(Main.spriteBatch, heart, Projectile.rotation, size + 4f, size * 0.16f * fade, Light.Of(Projectile.ai[0]) * fade, 2.2f);
		MoonPixels.Crescent(Main.spriteBatch, heart, Projectile.rotation, size + 7f, size * 0.07f * fade, Color.White * fade, 1.9f);
		return false;
	}
}

// A sword of light that gathers behind its wielder and then flies the way the swing went. ai[0]: wait, ai[1]: its place.
public class LightSwordProj : BurstingProj
{
	protected override int Blast => 110;
	protected override Color Glow => Light.Gold;

	private bool Loosed => Projectile.localAI[0] > Projectile.ai[0];

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.DamageType = DamageClass.Melee;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 90;
	}

	public override bool ShouldUpdatePosition() => Loosed;

	public override bool? CanDamage() => Loosed ? null : false;

	protected override void Fly() {
		if (++Projectile.localAI[0] <= Projectile.ai[0]) {
			Vector2 ahead = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Projectile.Center = Main.player[Projectile.owner].MountedCenter - ahead * 52f
				+ ahead.RotatedBy(MathHelper.PiOver2) * Projectile.ai[1] * 38f;
			return;
		}
		// Only once clear of the wall it may have been summoned in.
		if (!Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height)) Projectile.tileCollide = true;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		var batch = Main.spriteBatch;
		Vector2 down = Projectile.velocity.SafeNormalize(Vector2.UnitY), side = down.RotatedBy(MathHelper.PiOver2);
		Vector2 guard = Projectile.Center - down * 22f;
		for (int i = -2; i <= 2; i++)
			MoonPixels.Line(batch, guard + side * i * 2f, Projectile.Center + down * (30f - Math.Abs(i) * 6f),
				i == 0 ? Color.White : Light.Blue);
		MoonPixels.Line(batch, guard - side * 18f - down * 5f, guard, Light.Gold);
		MoonPixels.Line(batch, guard, guard + side * 18f - down * 5f, Light.Gold);
		MoonPixels.Line(batch, guard - down * 16f, guard, Light.Gold);
		MoonPixels.Disc(batch, guard, 5f, new Color(230, 50, 80));
		return false;
	}
}

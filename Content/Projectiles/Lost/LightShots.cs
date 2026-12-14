using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Projectiles.Lost;

// A feather of light. ai[0]: gold, ai[1]: it seeks.
public class LightArrowProj : MoonDrawn
{
	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.arrow = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = 3;
		Projectile.timeLeft = 120;
		Projectile.extraUpdates = 1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Light.Trail(Projectile, Light.Of(Projectile.ai[0]));
		if (Projectile.ai[1] <= 0f || Projectile.timeLeft > 104) return;
		NPC prey = Light.Nearest(Projectile.Center, 420f);
		if (prey != null)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity,
				(prey.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Projectile.velocity.Length(), 0.08f);
	}

	public override void OnKill(int timeLeft) => MoonPixels.Burst(Projectile.Center, Light.Of(Projectile.ai[0]), 30f);

	public override bool PreDraw(ref Color lightColor) {
		Color color = Light.Of(Projectile.ai[0]);
		Vector2 back = -Projectile.rotation.ToRotationVector2(), side = back.RotatedBy(MathHelper.PiOver2);
		MoonPixels.Line(Main.spriteBatch, Projectile.Center + back * 30f, Projectile.Center, color);
		for (int i = 1; i <= 3; i++) {
			Vector2 root = Projectile.Center + back * (10f + i * 7f);
			MoonPixels.Line(Main.spriteBatch, root, root + back * 8f + side * 7f, color);
			MoonPixels.Line(Main.spriteBatch, root, root + back * 8f - side * 7f, color);
		}
		MoonPixels.Star(Main.spriteBatch, Projectile.Center, 9f, color, Projectile.rotation);
		return false;
	}
}

// The crystal of the staff, thrown: it breaks into light where it lands. ai[0]: gold.
public class LightLanceProj : BurstingProj
{
	protected override int Blast => 96;
	protected override Color Glow => Light.Of(Projectile.ai[0]);

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.DamageType = DamageClass.Magic;
		Projectile.timeLeft = 70;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		Vector2 ahead = Projectile.rotation.ToRotationVector2(), side = ahead.RotatedBy(MathHelper.PiOver2);
		Vector2 tip = Projectile.Center + ahead * 18f, tail = Projectile.Center - ahead * 18f;
		foreach (float s in new[] { -7f, 7f }) {
			MoonPixels.Line(Main.spriteBatch, tail, Projectile.Center + side * s, Glow);
			MoonPixels.Line(Main.spriteBatch, Projectile.Center + side * s, tip, Glow);
		}
		MoonPixels.Line(Main.spriteBatch, tail - ahead * 16f, tip, Color.White);
		return false;
	}
}

// A moment of light that hurts everything around it. ai[0]: gold.
public class LightBurstProj : MoonDrawn
{
	public override void SetDefaults() {
		Projectile.width = Projectile.height = 90;
		Projectile.friendly = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 14;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (Projectile.localAI[0]++ == 0f) MoonPixels.Burst(Projectile.Center, Light.Of(Projectile.ai[0]), 60f);
	}

	public override bool PreDraw(ref Color lightColor) {
		float t = Projectile.timeLeft / 14f;
		MoonPixels.Star(Main.spriteBatch, Projectile.Center, 56f * MathF.Sin(MathHelper.Pi * t), Light.Of(Projectile.ai[0]));
		MoonPixels.Star(Main.spriteBatch, Projectile.Center, 30f * t, Color.White, MathHelper.PiOver4);
		return false;
	}
}

// A shard of the true whip that hunts on its own.
public class LightShardProj : MoonDrawn
{
	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.penetrate = 2;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 90;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Light.Trail(Projectile, Light.Gold);
		NPC prey = Projectile.timeLeft < 78 ? Light.Nearest(Projectile.Center, 500f) : null;
		if (prey != null)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (prey.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f, 0.12f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 ahead = Projectile.rotation.ToRotationVector2(), side = ahead.RotatedBy(MathHelper.PiOver2);
		MoonPixels.Line(Main.spriteBatch, Projectile.Center - ahead * 12f, Projectile.Center + ahead * 12f, Color.White);
		MoonPixels.Line(Main.spriteBatch, Projectile.Center - side * 6f, Projectile.Center + ahead * 12f, Light.Blue);
		MoonPixels.Line(Main.spriteBatch, Projectile.Center + side * 6f, Projectile.Center + ahead * 12f, Light.Blue);
		MoonPixels.Disc(Main.spriteBatch, Projectile.Center - ahead * 12f, 3f, Light.Gold);
		return false;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Transmuted;

// A red meteor shot by the bow: heavy, so it arcs down, and it splashes embers where it lands.
public class BloodMeteorProj : BurstingProj
{
	internal static readonly Color Crimson = new(225, 30, 55), Ember = new(255, 100, 80), Core = new(90, 10, 25);

	protected override int Blast => 90;
	protected override Color Glow => Crimson;

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.timeLeft = 90;
	}

	protected override void Fly() {
		Projectile.velocity.Y += 0.14f;
		if (Main.rand.NextBool(3))
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center, Main.rand.NextVector2Circular(1.5f, 1.5f), Ember, 24, 0.12f);
	}

	protected override void Exploded() {
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Ember, 12, 6f, 0.25f);
		for (int i = 0; i < 4; i++)
			new SmokeParticle(Projectile.Center, Main.rand.NextVector2Circular(2f, 2f), Core, 0.6f, 1.6f, 30).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitY);
		for (int i = 4; i >= 1; i--)
			PixelShapes.Disc(Main.spriteBatch, Projectile.Center + back * i * 8f, 8f - i * 1.5f, Crimson, i > 2);
		PixelShapes.Disc(Main.spriteBatch, Projectile.Center, 9f, Core);
		PixelShapes.Disc(Main.spriteBatch, Projectile.Center, 6f, Crimson);
		MoonPixels.Crescent(Main.spriteBatch, Projectile.Center, Projectile.rotation, 8f, 3f, Ember, 1.8f);
		return false;
	}
}

public class EmberPelletProj : BurstingProj
{
	internal static readonly Color Ember = new(255, 140, 60);

	protected override int Blast => 60;
	protected override Color Glow => Ember;

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.timeLeft = 30;
	}

	protected override void Exploded() => FlakeParticle.Spray(Flake.Grain, Projectile.Center, Ember, 5, 4f, 0.22f);

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		PixelShapes.Line(Main.spriteBatch, Projectile.Center - Projectile.velocity, Projectile.Center, Ember);
		PixelShapes.Disc(Main.spriteBatch, Projectile.Center, 4f, Color.White);
		return false;
	}
}

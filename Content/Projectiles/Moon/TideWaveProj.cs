using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A wall of tide that sweeps ahead, through walls and enemies alike.
public class TideWaveProj : ModProjectile
{
	private const float Half = 56f;
	private const int Life = 60;
	private static readonly Color Deep = new(35, 70, 170), Tide = new(70, 200, 215), Foam = new(225, 255, 250);

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 32;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Life;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	private Vector2 Side => Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * Half;

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.7f);
		for (int i = 0; i < 2; i++)
			new SparkParticle(Projectile.Center + Side * Main.rand.NextFloat(-1f, 1f), -Projectile.velocity * Main.rand.NextFloat(0.1f, 0.4f),
				i == 0 ? Foam : Tide, 0.9f, 22, 0.93f).Emit();
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		float point = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - Side,
			Projectile.Center + Side, 44f, ref point);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => MoonPixels.Burst(target.Center, Tide, 40f);

	public override bool PreDraw(ref Color lightColor) {
		var batch = Main.spriteBatch;
		float grown = Math.Min(1f, (Life - Projectile.timeLeft + 2) / 10f) * Math.Min(1f, Projectile.timeLeft / 8f);
		Vector2 ahead = Projectile.rotation.ToRotationVector2();
		MoonPixels.Crescent(batch, Projectile.Center - ahead * 48f, Projectile.rotation, 62f, 13f * grown, Deep, 2.2f);
		MoonPixels.Crescent(batch, Projectile.Center - ahead * 34f, Projectile.rotation, 56f, 9f * grown, Tide, 2f);
		MoonPixels.Crescent(batch, Projectile.Center - ahead * 22f, Projectile.rotation, 52f, 4f * grown, Foam, 1.8f);
		return false;
	}
}

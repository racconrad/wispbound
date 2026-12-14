using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A shard of a released moon that seeks its prey. ai[0]: the target; ai[1]: the moon.
public class MoonVolleyProj : ModProjectile
{
	private const float Speed = 16f, TurnTicks = 40f;

	private Color Tint => MoonTide.Tint((Blessing)(int)Projectile.ai[1]);

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Generic;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 180;
		Projectile.extraUpdates = 1;
		// The blow is split into many shots, so defense must not be charged once per shot.
		Projectile.ArmorPenetration = 100;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		NPC target = Main.npc[(int)Projectile.ai[0]];
		if (target.active && target.CanBeChasedBy()) {
			// The turn tightens with time, so a shard fans out first and still lands.
			Vector2 wanted = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * Speed;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, Math.Min(1f, ++Projectile.localAI[0] / TurnTicks));
		}
		if (Main.rand.NextBool(3)) new SparkParticle(Projectile.Center, Vector2.Zero, Tint, 0.9f, 18, 0.94f).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		MoonPixels.Crescent(Main.spriteBatch, Projectile.Center, Projectile.velocity.ToRotation(), 10f, 5f, Tint, 1.1f);
		return false;
	}
}

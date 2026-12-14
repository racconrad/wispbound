using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// The blow the sovereign's sigil adds to a released moon. ai[0]: 1 to ride along with a dash; ai[1]: the moon.
public class MoonSigilBurstProj : ModProjectile
{
	private const int Spread = 24;
	private const float Wide = 360f, Dash = 80f;

	private bool Rides => Projectile.ai[0] == 1f;
	private float Radius => Rides ? Dash : Wide * Math.Min(1f, (Life - Projectile.timeLeft + 1) / (float)Spread);
	private int Life => Rides ? MoonPowers.DashTicks : Spread;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 600;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Generic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Spread;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (Projectile.localAI[0] == 0f) {
			Projectile.localAI[0] = 1f;
			Projectile.timeLeft = Life;
			Color tint = MoonTide.Tint((Blessing)(int)Projectile.ai[1]);
			for (int i = 0; i < 8 && !Rides; i++)
				new MoonPhaseParticle(Projectile.Center + (i * MathHelper.PiOver4).ToRotationVector2() * 90f, i % 3, tint, 34).Emit(600f);
		}
		if (Rides) Projectile.Center = Main.player[Projectile.owner].Center;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
		Vector2.Distance(Projectile.Center, Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight())) <= Radius;

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		new TwinkleParticle(target.Center, MoonTide.Tint((Blessing)(int)Projectile.ai[1]), 26f, 18).Emit();

	public override bool PreDraw(ref Color lightColor) {
		Color tint = MoonTide.Tint((Blessing)(int)Projectile.ai[1]);
		float fade = Rides ? 1f : Projectile.timeLeft / (float)Spread;
		for (int i = 0; i < 4; i++)
			MoonPixels.Crescent(Main.spriteBatch, Projectile.Center, Main.GameUpdateCount * 0.2f + i * MathHelper.PiOver2, Radius,
				10f * fade + 2f, i % 2 == 0 ? tint : Color.White * fade, 1.1f);
		MoonPixels.Ring(Main.spriteBatch, Projectile.Center, Radius * 0.8f, Vector2.One, tint * fade);
		return false;
	}
}

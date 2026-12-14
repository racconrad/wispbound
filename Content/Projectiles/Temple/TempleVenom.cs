using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Temple;

/// <summary>The crawler's spit: a lob that leaves venom in whoever it hits.</summary>
public class TempleVenom : ModProjectile
{
	public const float Gravity = 0.2f;

	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SalamanderSpit;

	public override void SetStaticDefaults() => Main.projFrames[Type] = Main.projFrames[ProjectileID.SalamanderSpit];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.hostile = true;
		Projectile.timeLeft = 240;
	}

	public override void AI() {
		Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + Gravity, 12f);
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		if (Main.dedServ) return;
		Dust drip = Dust.NewDustPerfect(Projectile.Center, DustID.Venom, Projectile.velocity * 0.1f, 0, default, 1.2f);
		drip.noGravity = true;
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Venom, 180);

	public override void OnKill(int timeLeft) {
		for (int i = 0; i < 10; i++) Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Venom);
	}
}

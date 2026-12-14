using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Underworld;

public class HatchlingJet : ModProjectile
{
	public override void SetDefaults() {
		Projectile.width = 12;
		Projectile.height = 12;
		Projectile.hostile = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 22;
		Projectile.light = 0.45f;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		if (Main.netMode == NetmodeID.Server) return;
		VfxArt.SpawnDust(Projectile.Center - Projectile.velocity, Projectile.velocity * 0.15f, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.OnFire, 90);
}

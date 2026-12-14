using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Events;

public class HuntArrow : ModProjectile
{
	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 900;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 150;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.15f, 0.3f, 0.35f);
	}
}

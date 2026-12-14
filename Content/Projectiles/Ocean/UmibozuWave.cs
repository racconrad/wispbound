using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Ocean;

public class UmibozuWave : ModProjectile
{
	public override void SetDefaults() {
		Projectile.width = 18;
		Projectile.height = 24;
		Projectile.hostile = true;
		Projectile.timeLeft = 75;
		Projectile.tileCollide = true;
	}

	public override void AI() {
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
		if (!Main.dedServ && Main.rand.NextBool(2))
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Water);
	}
}

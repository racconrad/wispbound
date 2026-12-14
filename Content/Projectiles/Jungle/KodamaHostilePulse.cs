using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Jungle;

public class KodamaHostilePulse : ModProjectile
{
	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.timeLeft = 150;
		Projectile.tileCollide = false;
	}

	public override void AI() {
		Projectile.rotation += 0.2f;
		if (!Main.dedServ && Main.rand.NextBool(3))
			VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.2f, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
	}
}

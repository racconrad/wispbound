using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky
{
	public class AcolyteLamentBladeProj : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			float targetY = Projectile.ai[0];
			float driftDir = Projectile.ai[1] >= 0f ? 1f : -1f;
			if (Projectile.Center.Y < targetY) {
				Projectile.velocity.Y = MathHelper.Lerp(Projectile.velocity.Y, 5.4f, 0.08f);
				Projectile.velocity.X *= 0.95f;
			}
			else {
				Projectile.velocity.Y = MathHelper.Lerp(Projectile.velocity.Y, 0.4f, 0.08f);
				Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, driftDir * 4.4f, 0.07f);
			}
			Projectile.rotation += 0.16f * driftDir;
			Lighting.AddLight(Projectile.Center, 0.22f, 0.24f, 0.52f);

			if (!Main.dedServ && Main.rand.NextBool(3)) {
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.15f, DustID.TintableDustLighted, BossColors.Sirin, 0.9f);
			}
		}
	}
}

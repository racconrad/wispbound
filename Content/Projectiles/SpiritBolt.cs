using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class SpiritBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.aiStyle = -1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
			Projectile.penetrate = 1;
			Projectile.light = 0.6f;
			CooldownSlot = ImmunityCooldownID.Bosses;
		}

		public override void AI() {
			Projectile.rotation += 0.12f;
			if (Main.netMode != NetmodeID.Server) {
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.15f, DustID.TintableDustLighted, VfxPalette.For(this), 1.1f);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}

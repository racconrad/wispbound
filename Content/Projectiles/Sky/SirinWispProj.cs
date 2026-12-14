using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Sky
{
	public class SirinWispProj : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 75;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity.X *= 0.97f;
			Projectile.velocity.Y = MathHelper.Lerp(Projectile.velocity.Y, 0.55f, 0.05f);
			Lighting.AddLight(Projectile.Center, 0.2f, 0.24f, 0.48f);

		}
	}
}

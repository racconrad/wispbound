using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public abstract class ResonantArrowProjectile : ModProjectile, IMarkSource
	{
		public abstract Mark Mark { get; }

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.arrow = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] >= 20f)
				Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.065f, -16f, 16f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnKill(int timeLeft) {
			if (!Main.dedServ && timeLeft > 0)
				Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
		}
	}
}

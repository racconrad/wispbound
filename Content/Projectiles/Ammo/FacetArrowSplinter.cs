using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public class FacetArrowSplinter : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Shard;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 22;
		}

		public override void AI() =>
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
	}
}

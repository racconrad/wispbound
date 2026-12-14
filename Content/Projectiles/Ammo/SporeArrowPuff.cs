using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public class SporeArrowPuff : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Spore;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 24;
		}

		public override void AI() {
			Projectile.rotation += 0.025f;
			Projectile.alpha = (24 - Projectile.timeLeft) * 10;
		}
	}
}

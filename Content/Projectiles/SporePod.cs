using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	public class SporePod : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Spore;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.aiStyle = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.18f, 10f);
			Projectile.rotation += Projectile.velocity.X * 0.06f;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer)
				Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<FriendlySporeCloud>(), System.Math.Max(1, (int)(Projectile.damage * 0.4f)), 0f, Projectile.owner);
		}
	}
}

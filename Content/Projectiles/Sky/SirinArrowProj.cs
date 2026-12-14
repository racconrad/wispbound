using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Sky
{
	public class SirinArrowProj : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.arrow = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.14f;
			if (Projectile.velocity.Y > 14f) Projectile.velocity.Y = 14f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.22f, 0.25f, 0.52f);

		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				int wispType = ModContent.ProjectileType<SirinWispProj>();
				int dmg = System.Math.Max(1, (int)(Projectile.damage * 0.55f));
				for (int dir = -1; dir <= 1; dir += 2) {
					Vector2 vel = new Vector2(dir * 3.4f, -1.2f);
					Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, vel, wispType, dmg, 1f, Projectile.owner);
				}
			}
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Veil
{
	public class ChochinShot : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 60;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.X * 0.055f;
			Projectile.velocity.Y += 0.08f;
			if (!Main.dedServ)
				Lighting.AddLight(Projectile.Center, 0.26f, 0.36f, 0.44f);

			if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 10f == 1f)
				DropLight();
		}

		private void DropLight() {
			int lightType = ModContent.ProjectileType<ChochinLight>();
			Vector2 center = Projectile.Center;
			int newLight = Projectile.NewProjectile(Projectile.GetSource_FromThis(), center, Vector2.Zero,
				lightType, 0, 0f, Projectile.owner);
			if (newLight >= Main.maxProjectiles)
				return;

			int arcDamage = Math.Max(1, (int)MathF.Round(Projectile.damage * 0.29f));
			foreach (Projectile light in Main.ActiveProjectiles) {
				if (light.type != lightType || light.owner != Projectile.owner || light.whoAmI == newLight)
					continue;

				Vector2 span = center - light.Center;
				float distance = span.LengthSquared();
				if (distance > 96f * 96f || distance < 4f
					|| !Collision.CanHitLine(center, 1, 1, light.Center, 1, 1))
					continue;

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), center - span * 0.5f, Vector2.Zero,
					ModContent.ProjectileType<ChochinArc>(), arcDamage, 0f, Projectile.owner, span.X, span.Y);
			}
		}
	}
}

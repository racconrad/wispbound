using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public class FacetArrowProjectile : ResonantArrowProjectile
	{
		public override Mark Mark => Mark.Shard;

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Main.myPlayer != Projectile.owner) return true;

			Vector2 rebound = oldVelocity;
			if (Projectile.velocity.X != oldVelocity.X) rebound.X = -rebound.X;
			if (Projectile.velocity.Y != oldVelocity.Y) rebound.Y = -rebound.Y;
			rebound = rebound.SafeNormalize(-Vector2.UnitY) * 6f;

			int damage = Math.Max(1, Projectile.damage / 3);
			int type = ModContent.ProjectileType<FacetArrowSplinter>();
			for (int side = -1; side <= 1; side += 2)
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
					rebound.RotatedBy(side * 0.38f), type, damage, Projectile.knockBack * 0.3f, Projectile.owner);
			return true;
		}
	}
}

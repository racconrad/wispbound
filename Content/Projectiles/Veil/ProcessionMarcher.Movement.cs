using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles.Veil
{
	public partial class ProcessionMarcher
	{
		private void Follow(Player owner, Vector2 goal) {
			Vector2 offset = goal - Projectile.Center;
			if ((Math.Abs(offset.X) > 620f || Math.Abs(offset.Y) > 300f || Projectile.ai[0] >= 100f)
				&& Projectile.owner == Main.myPlayer) {
				Vector2 destination = goal - Projectile.Size * 0.5f;
				Projectile.Center = Collision.SolidCollision(destination, Projectile.width, Projectile.height)
					? owner.Bottom - new Vector2(0f, Height * 0.5f) : goal;
				Projectile.velocity = Vector2.Zero;
				Projectile.ai[0] = 0f;
				Projectile.netUpdate = true;
				offset = goal - Projectile.Center;
			}

			float desired = Math.Abs(offset.X) > 4f ? MathHelper.Clamp(offset.X * 0.18f, -8f, 8f) : 0f;
			bool grounded = Projectile.velocity.Y == 0f;
			Projectile.ai[0] = Math.Abs(desired) > 1f && Math.Abs(Projectile.velocity.X) < 0.5f
				? Projectile.ai[0] + 1f : 0f;
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, desired, 0.25f);
			Projectile.velocity.Y = Math.Min(10f, Projectile.velocity.Y + 0.35f);
			if (grounded && Math.Abs(desired) > 0.4f) {
				float stepSpeed = 1f;
				Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width,
					Projectile.height, ref stepSpeed, ref Projectile.gfxOffY);
				Vector2 step = new Vector2(10f * Math.Sign(desired), 0f);
				if (offset.Y < -22f || Collision.SolidCollision(Projectile.position + step, Projectile.width, Projectile.height))
					Projectile.velocity.Y = -7f;
			}
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough,
			ref Vector2 hitboxCenterFrac) {
			fallThrough = Main.player[Projectile.owner].Bottom.Y > Projectile.Bottom.Y + 20f;
			return true;
		}
	}
}

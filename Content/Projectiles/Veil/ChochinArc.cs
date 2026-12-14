using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Veil
{
	public class ChochinArc : ModProjectile, IMarkSource
	{
		private const int Segments = 4;
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 112;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 12;
			Projectile.usesIDStaticNPCImmunity = true;
			Projectile.idStaticNPCHitCooldown = 30;
		}

		public override bool? CanCutTiles() => false;

		private Vector2 Point(int segment) {
			Vector2 span = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			Vector2 point = Projectile.Center + span * (segment / (float)Segments - 0.5f);
			if (segment is > 0 and < Segments) {
				Vector2 normal = new Vector2(-span.Y, span.X).SafeNormalize(Vector2.Zero);
				point += normal * (segment % 2 == 0 ? -4f : 4f);
			}
			return point;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			for (int i = 0; i < Segments; i++) {
				float collisionPoint = 0f;
				if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
					Point(i), Point(i + 1), 7f, ref collisionPoint))
					return true;
			}
			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			Color color = Color.White * (Projectile.timeLeft / 12f);
			for (int i = 0; i < Segments; i++) {
				Vector2 start = Point(i);
				Vector2 span = Point(i + 1) - start;
				// Tiled along the segment, cropping the last piece, so the arc keeps its pixel size.
				Vector2 along = span.SafeNormalize(Vector2.UnitX);
				for (float at = 0f; at < span.Length() + 1f; at += texture.Width) {
					Rectangle piece = new(0, 0, (int)Math.Min(texture.Width, span.Length() + 1f - at), texture.Height);
					Main.EntitySpriteDraw(texture, start + along * at - Main.screenPosition, piece, color, span.ToRotation(),
						new Vector2(0f, texture.Height / 2f), 1f, SpriteEffects.None, 0);
				}
			}
			return false;
		}
	}
}

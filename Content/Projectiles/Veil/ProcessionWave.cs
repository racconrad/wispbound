using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Veil
{
	public class ProcessionWave : ModProjectile, IMarkSource
	{
		private const float Expansion = 4.5f;
		private const float Thickness = 9f;
		private const int Lifetime = 44;
		private float Radius => Projectile.ai[0] * Expansion;
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 416;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;
		public override bool? CanCutTiles() => false;

		public override void AI() {
			Projectile.ai[0]++;
			if (Main.netMode == NetmodeID.MultiplayerClient)
				return;

			foreach (Projectile hostile in Main.ActiveProjectiles) {
				if (hostile.damage <= 60 && VeilProjectileAncestry.CanErase(hostile) && IntersectsRing(hostile.Hitbox))
					VeilProjectileAncestry.Erase(hostile);
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => IntersectsRing(targetHitbox);

		private bool IntersectsRing(Rectangle target) {
			Vector2 center = Projectile.Center;
			float closestX = MathHelper.Clamp(center.X, target.Left, target.Right) - center.X;
			float closestY = MathHelper.Clamp(center.Y, target.Top, target.Bottom) - center.Y;
			float outer = Radius + Thickness;
			if (closestX * closestX + closestY * closestY > outer * outer)
				return false;

			float farthestX = Math.Max(Math.Abs(target.Left - center.X), Math.Abs(target.Right - center.X));
			float farthestY = Math.Max(Math.Abs(target.Top - center.Y), Math.Abs(target.Bottom - center.Y));
			float inner = Math.Max(0f, Radius - Thickness - Expansion);
			return farthestX * farthestX + farthestY * farthestY >= inner * inner;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			int count = Math.Max(8, (int)(Radius * MathHelper.TwoPi / 16f));
			float fade = MathHelper.Clamp(Projectile.timeLeft / 9f, 0f, 1f);
			for (int i = 0; i < count; i++) {
				float angle = MathHelper.TwoPi * i / count;
				Vector2 at = Projectile.Center + angle.ToRotationVector2() * Radius;
				Main.EntitySpriteDraw(texture, at - Main.screenPosition, null, Color.White * fade,
					angle + MathHelper.PiOver2, texture.Size() * 0.5f, 1f, SpriteEffects.None, 0);
			}
			return false;
		}
	}
}

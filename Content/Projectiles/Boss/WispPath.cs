using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Boss
{
	// A winding route from Center to (ai[0], ai[1]): drawn first, then set alight from start to end.
	public class WispPath : ModProjectile
	{
		private const int DrawTicks = 45;
		private const int Ignition = 90;
		private const int BurnTicks = 30;
		private const int HotTicks = 18;
		private const int Life = Ignition + BurnTicks + HotTicks;
		private const int Segments = 32;

		private int Age => Life - Projectile.timeLeft;

		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 2000;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.aiStyle = -1;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Life;
			CooldownSlot = ImmunityCooldownID.Bosses;
		}

		private Vector2 Point(float along) {
			Vector2 end = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			Vector2 side = (end - Projectile.Center).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			return Vector2.Lerp(Projectile.Center, end, along)
				+ side * Projectile.ai[2] * (float)System.Math.Sin(along * MathHelper.TwoPi);
		}

		private bool Hot(float along) {
			float front = (Age - Ignition) / (float)BurnTicks;
			return Age >= Ignition && along <= front && along >= front - HotTicks / (float)BurnTicks;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Age >= Ignition ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			for (int i = 0; i < Segments; i++) {
				if (Hot(i / (float)Segments) && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(),
					targetHitbox.Size(), Point(i / (float)Segments), Point((i + 1f) / Segments), 18f, ref point)) {
					return true;
				}
			}
			return false;
		}

		public override void AI() {
			if (Age == Ignition) {
				BossAudio.Play(BossAudio.ElderWispChime, Projectile.Center);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			for (int i = 0; i <= Segments; i++) {
				float along = i / (float)Segments;
				if (along > Age / (float)DrawTicks) {
					break;
				}
				bool hot = Hot(along);
				Vector2 position = Point(along);
				if (hot) VfxTextures.Bloom(Main.spriteBatch, position - Main.screenPosition, BossColors.ElderTeal, 20f, 0.8f);
				BossDraw.Sprite(texture, position, hot ? Color.White : Color.White * 0.45f);
				if (hot) {
					Lighting.AddLight(position, 0.3f, 0.8f, 0.9f);
				}
			}
			return false;
		}
	}
}

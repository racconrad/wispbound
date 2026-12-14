using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class PrismBounceBeam : ModProjectile
	{
		private const int MaxBounces = 2;

		public override string Texture => "Wispbound/Content/Projectiles/ShardBurst";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 18;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 2;
			Projectile.timeLeft = 180;
			Projectile.aiStyle = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Color tint = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.9f + Projectile.ai[0] * 0.25f) % 1f, 0.85f, 0.72f);
			Lighting.AddLight(Projectile.Center, tint.ToVector3() * 0.6f);
			if (!Main.dedServ && Main.rand.NextBool(3)) {
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.12f, DustID.TintableDustLighted, tint, 0.9f);
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.ai[0] >= MaxBounces)
				return true;
			Projectile.ai[0]++;
			if (Projectile.velocity.X != oldVelocity.X)
				Projectile.velocity.X = -oldVelocity.X;
			if (Projectile.velocity.Y != oldVelocity.Y)
				Projectile.velocity.Y = -oldVelocity.Y;
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item10 with { Pitch = 0.35f + Projectile.ai[0] * 0.15f, Volume = 0.7f }, Projectile.Center);
				VfxArt.DustBurst(Projectile.Center, new Color(175, 225, 255), 8, 6f, 2.8f, 0.95f);
			}
			Projectile.netUpdate = true;
			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			Color outer = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.9f + Projectile.ai[0] * 0.25f) % 1f, 0.85f, 0.68f);
			Vector2 prev = Projectile.Center;
			for (int i = 0; i < Projectile.oldPos.Length; i++) {
				if (Projectile.oldPos[i] == Vector2.Zero)
					break;
				Vector2 pt = Projectile.oldPos[i] + Projectile.Size * 0.5f;
				if (Vector2.DistanceSquared(prev, pt) > 64f * 64f)
					break;
				float fade = 1f - i / (float)Projectile.oldPos.Length;
				EnemyBeamDraw.Ray(Main.spriteBatch, prev, pt, outer, 2.6f * fade + 0.8f, RayStyle.Prism, fade);
				prev = pt;
			}
			VfxArt.Flare(Main.spriteBatch, Projectile.Center - Main.screenPosition, outer, Projectile.rotation, new Vector2(10f, 5f), 0.45f);
			return false;
		}
	}
}

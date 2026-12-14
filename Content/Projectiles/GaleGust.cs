using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class GaleGust : ModProjectile
	{
		private const float PlayerRadius = 92f;
		private const float ProjRadius = 115f;

		public override string Texture => "Wispbound/Content/Projectiles/StaticBolt";

		public override void SetDefaults() {
			Projectile.width = 96;
			Projectile.height = 96;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 72;
			Projectile.aiStyle = -1;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Projectile.rotation = dir.ToRotation();
			float strength = MathHelper.Clamp(Projectile.timeLeft / 18f, 0f, 1f);

			if (!Main.dedServ) {
				Player local = Main.LocalPlayer;
				if (local.active && !local.dead && local.Center.DistanceSQ(Projectile.Center) < PlayerRadius * PlayerRadius) {
					local.velocity += dir * (0.72f * strength);
					if (local.velocity.Length() > 11.5f)
						local.velocity = local.velocity.SafeNormalize(dir) * 11.5f;
				}
			}

			foreach (Projectile other in Main.ActiveProjectiles) {
				if (!other.friendly || other.hostile || other.whoAmI == Projectile.whoAmI)
					continue;
				if (other.minion || other.sentry || other.Center.DistanceSQ(Projectile.Center) > ProjRadius * ProjRadius)
					continue;
				float speed = other.velocity.Length();
				if (speed < 0.8f)
					continue;
				Vector2 perp = new(-dir.Y, dir.X);
				float side = Vector2.Dot(other.Center - Projectile.Center, perp) >= 0f ? 1f : -1f;
				Vector2 deflect = (dir * 0.75f + perp * (0.65f * side)) * (1.25f * strength);
				other.velocity = (other.velocity + deflect).SafeNormalize(dir) * speed;
			}

			if (!Main.dedServ) {
				for (int i = 0; i < 2; i++) {
					Vector2 offset = Main.rand.NextVector2Circular(44f, 44f);
					VfxArt.SpawnDust(Projectile.Center + offset, dir * Main.rand.NextFloat(4f, 8f),
						DustID.TintableDustLighted, new Color(215, 245, 255), Main.rand.NextFloat(0.9f, 1.3f));
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Vector2 perp = new(-dir.Y, dir.X);
			float fade = MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f) * MathHelper.Clamp((72 - Projectile.timeLeft) / 10f, 0f, 1f);
			Color wind = new Color(195, 240, 255, 0) * (0.65f * fade);
			for (int i = -1; i <= 1; i++) {
				float wave = MathF.Sin(Main.GlobalTimeWrappedHourly * 14f + i * 2f) * 8f;
				Vector2 start = Projectile.Center - dir * 32f + perp * (i * 22f + wave);
				Vector2 end = Projectile.Center + dir * 34f + perp * (i * 18f - wave);
				EnemyBeamDraw.Line(Main.spriteBatch, start, end, wind, 3.2f);
			}
			VfxArt.Ring(Main.spriteBatch, Projectile.Center - Main.screenPosition, new Color(180, 235, 255), Projectile.rotation, 38f, 0.3f * fade);
			return false;
		}
	}
}

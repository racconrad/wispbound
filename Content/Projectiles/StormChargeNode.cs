using Wispbound.Common.Vfx.Rays;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class StormChargeNode : ModProjectile
	{
		private const int StrikeTicks = 16;
		private const float MaxDrop = 440f;

		public override string Texture => "Wispbound/Content/Projectiles/StaticBolt";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 220;
			Projectile.aiStyle = -1;
		}

		public override bool? CanDamage() => Projectile.ai[1] > 0f ? null : false;

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			if (Projectile.localAI[0] <= 0f)
				Projectile.localAI[0] = FindDropLength();

			if (Projectile.ai[1] <= 0f) {
				Projectile.ai[0]--;
				Lighting.AddLight(Projectile.Center, 0.35f, 0.55f, 0.75f);
				if (!Main.dedServ && (int)Projectile.ai[0] % 5 == 0) {
					VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), Vector2.UnitY * 1.4f,
						DustID.TintableDustLighted, new Color(170, 235, 255), 0.85f);
				}
				if (Projectile.ai[0] <= 0f) {
					Projectile.ai[1] = StrikeTicks;
					Projectile.timeLeft = StrikeTicks;
					if (!Main.dedServ) {
						SoundEngine.PlaySound(SoundID.Item122 with { Pitch = 0.25f, Volume = 0.7f }, Projectile.Center);
						Vector2 foot = Projectile.Center + Vector2.UnitY * Projectile.localAI[0];
						VfxArt.DustBurst(foot, new Color(170, 235, 255), 10, 12f, 3.2f, 1.05f);
					}
				}
				return;
			}
			Projectile.ai[1]--;
			Lighting.AddLight(Projectile.Center + Vector2.UnitY * (Projectile.localAI[0] * 0.5f), 0.7f, 0.85f, 1f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Projectile.ai[1] <= 0f)
				return false;
			Vector2 end = Projectile.Center + Vector2.UnitY * Projectile.localAI[0];
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Projectile.Center, end, 18f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 top = Projectile.Center;
			float len = Projectile.localAI[0] > 0f ? Projectile.localAI[0] : MaxDrop;
			Vector2 bottom = top + Vector2.UnitY * len;

			if (Projectile.ai[1] <= 0f) {
				float warn = MathHelper.Clamp(1f - Projectile.ai[0] / 36f, 0.15f, 1f);
				EnemyBeamDraw.Line(Main.spriteBatch, top, bottom, new Color(145, 220, 255, 0) * (0.35f * warn), 2f);
				VfxArt.Flare(Main.spriteBatch, top - Main.screenPosition, new Color(180, 240, 255),
					Main.GlobalTimeWrappedHourly * 4f, new Vector2(10f + 4f * warn), 0.4f);
				return false;
			}

			float fade = Projectile.ai[1] / StrikeTicks;
            RayVfx.Draw(Main.spriteBatch, top - Main.screenPosition, bottom - Main.screenPosition,
                new Color(110, 210, 255), 18f, fade, RayStyle.Electric, Projectile.whoAmI);
			return false;
		}

		private float FindDropLength() {
			for (float y = 32f; y <= MaxDrop; y += 16f) {
				Point tile = (Projectile.Center + Vector2.UnitY * y).ToTileCoordinates();
				if (WorldGen.InWorld(tile.X, tile.Y, 2) && WorldGen.SolidTile(tile.X, tile.Y))
					return y + 12f;
			}
			return MaxDrop;
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class SporeRingShroom : ModProjectile
	{
		private const int BurstTicks = 14;

		public override string Texture => "Wispbound/Content/Projectiles/SporePod";

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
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
			if (Projectile.ai[1] <= 0f) {
				if (Projectile.localAI[0] == 0f)
					Projectile.localAI[0] = MathF.Max(Projectile.ai[0], 36f);
				Projectile.ai[0]--;
				float progress = 1f - MathHelper.Clamp(Projectile.ai[0] / Projectile.localAI[0], 0f, 1f);
				if (!Main.dedServ && Projectile.ai[0] <= 24f && (int)Projectile.ai[0] % 4 == 0) {
					VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(12f, 12f), new Vector2(0f, -1.2f),
						DustID.TintableDustLighted, BossColors.Mire, 1f);
				}
				Lighting.AddLight(Projectile.Center, 0.15f * progress, 0.45f * progress, 0.12f * progress);
				if (Projectile.ai[0] <= 0f) {
					Projectile.ai[1] = BurstTicks;
					Projectile.timeLeft = BurstTicks;
					Projectile.Resize(56, 56);
					if (!Main.dedServ) {
						SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = 0.35f, Volume = 0.65f }, Projectile.Center);
						VfxArt.DustBurst(Projectile.Center, BossColors.Mire, 14, 18f, 3.6f, 1.15f);
					}
				}
				return;
			}
			Projectile.ai[1]--;
			Projectile.alpha = (int)(255f * (1f - Projectile.ai[1] / BurstTicks));
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Poisoned, 180);

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.ai[1] > 0f) {
				float fade = Projectile.ai[1] / BurstTicks;
				VfxArt.Ring(Main.spriteBatch, Projectile.Center - Main.screenPosition,
					BossColors.Mire, 0f, 30f * (1.2f - fade * 0.6f), fade * 0.9f);
				return false;
			}
			if (Projectile.ai[0] <= 24f) {
				float warn = 1f - Projectile.ai[0] / 24f;
				VfxArt.Ring(Main.spriteBatch, Projectile.Center - Main.screenPosition,
					new Color(180, 255, 110), 0f, 14f + 14f * warn, 0.35f + 0.5f * warn);
			}
			return true;
		}
	}
}

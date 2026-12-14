using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Buffs.Sky;

namespace Wispbound.Content.Projectiles.Sky
{
	public class JoyNoteProj : ModProjectile
	{
		private bool _grazed;

		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 220;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			float phase = Projectile.ai[0];
			bool soloEcho = Projectile.ai[1] >= 1f;

			float waveY = MathF.Cos(Projectile.localAI[0] * 0.11f + phase) * 2.4f;
			if (soloEcho && Projectile.timeLeft < 75)
				waveY += 2.2f;
			Projectile.velocity.Y = waveY;
			Projectile.rotation = MathF.Sin(Projectile.localAI[0] * 0.14f + phase) * 0.22f;

			Lighting.AddLight(Projectile.Center, 0.55f, 0.45f, 0.16f);
			if (!Main.dedServ && Main.rand.NextBool(3)) {
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.1f, DustID.TintableDustLighted, BossColors.Alkonost, 1.05f);
			}

			CheckGrazeBonus();
		}

		private void CheckGrazeBonus() {
			if (Main.dedServ || _grazed || Projectile.localAI[0] < 12f) return;
			Player local = Main.LocalPlayer;
			if (!local.active || local.dead || local.immune) return;
			float distSq = Vector2.DistanceSquared(local.Center, Projectile.Center);
			if (distSq > 28f * 28f && distSq <= 78f * 78f) {
				_grazed = true;
				local.AddBuff(ModContent.BuffType<JoyfulLiftBuff>(), 150);
				for (int k = 0; k < 5; k++) {
					VfxArt.SpawnDust(local.Center, Main.rand.NextVector2Circular(2f, 2f), DustID.TintableDustLighted, BossColors.Alkonost, 0.9f);
				}
			}
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(ModContent.BuffType<RaptureDazeBuff>(), 90);
		}
	}
}

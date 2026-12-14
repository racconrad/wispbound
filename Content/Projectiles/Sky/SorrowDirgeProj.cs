using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Buffs.Sky;

namespace Wispbound.Content.Projectiles.Sky
{
	public class SorrowDirgeProj : ModProjectile
	{
		private const int Windup = 42;
		private bool IsReady => Projectile.localAI[0] >= Windup;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 230;
		}

		public override bool CanHitPlayer(Player target) => IsReady;

		public override void AI() {
			Projectile.localAI[0]++;
			float sign = Projectile.ai[0] >= 0f ? 1f : -1f;
			float baseY = Projectile.ai[1];
			float dirX = Projectile.ai[2] >= 0f ? 1f : -1f;

			if (!IsReady) {
				Projectile.velocity = Vector2.Zero;
				if (!Main.dedServ && (int)Projectile.localAI[0] % 4 == 0) {
					Vector2 off = Main.rand.NextVector2CircularEdge(22f, 22f);
					VfxArt.SpawnDust(Projectile.Center + off, -off * 0.08f, DustID.TintableDustLighted, BossColors.Sirin, 1f);
				}
				return;
			}

			float t = (Projectile.localAI[0] - Windup) * 0.075f;
			float targetY = baseY + sign * (74f + 46f * MathF.Sin(t));
			Projectile.velocity.X = dirX * 5.6f;
			Projectile.velocity.Y = (targetY - Projectile.Center.Y) * 0.25f;
			Projectile.rotation += 0.12f * sign;

			Lighting.AddLight(Projectile.Center, 0.25f, 0.28f, 0.6f);
			if (!Main.dedServ && Main.rand.NextBool(2)) {
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.12f, DustID.TintableDustLighted, BossColors.Sirin, 1.05f);
			}
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(ModContent.BuffType<SorrowWeightBuff>(), 120);
		}
	}
}

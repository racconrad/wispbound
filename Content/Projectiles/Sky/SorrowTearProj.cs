using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Buffs.Sky;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Content.Projectiles.Sky
{
	// Converging diagonal cadence note: holds along a telegraphed diagonal line, glides inward to cadence height (ai[1]),
	// then resolves horizontally outward along the cadence lane (ai[2] = horizontal sign, >0 means solo golden echo).
	public class SorrowTearProj : ModProjectile
	{
		private int HoldTicks => Math.Max(36, (int)Projectile.ai[0]);
		private bool IsHeld => Projectile.localAI[0] < HoldTicks;
		private float Side => Projectile.ai[2] >= 0f ? 1f : -1f;
		private bool SoloEcho => MathF.Abs(Projectile.ai[2]) > 1.5f;

		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 800;

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 220;
		}

		public override bool CanHitPlayer(Player target) => !IsHeld;

		public override void AI() {
			Projectile.localAI[0]++;
			if (IsHeld) {
				Projectile.velocity = Vector2.Zero;
				if (!Main.dedServ && (int)Projectile.localAI[0] % 5 == 0) {
					VfxArt.SpawnDust(Projectile.Center, new Vector2(-Side * 1.4f, 1.4f), DustID.TintableDustLighted, BossColors.Sirin, 0.9f);
				}
				return;
			}

			float cadenceY = Projectile.ai[1];
			if (Projectile.localAI[1] == 0f) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, new Vector2(-Side * 4.4f, 5.2f), 0.14f);
				if (Projectile.Center.Y >= cadenceY) {
					Projectile.localAI[1] = 1f;
					Projectile.velocity = new Vector2(-Side * 6.4f, SoloEcho ? -1.8f : 0f);
				}
			}
			else if (SoloEcho) {
				Projectile.velocity.Y = MathHelper.Lerp(Projectile.velocity.Y, -3.2f, 0.04f);
			}

			Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
			Color light = SoloEcho && Projectile.localAI[1] > 0f ? BossColors.Alkonost : BossColors.Sirin;
			Lighting.AddLight(Projectile.Center, light.R / 500f, light.G / 500f, light.B / 500f);
		}

		public override bool PreDraw(ref Color lightColor) {
			if (IsHeld) {
				float dy = Math.Max(40f, Projectile.ai[1] - Projectile.Center.Y);
				Vector2 end = Projectile.Center + new Vector2(-Side * dy * (4.4f / 5.2f), dy);
				float pulse = 0.25f + 0.45f * Math.Clamp(Projectile.localAI[0] / HoldTicks, 0f, 1f);
				BossDraw.Line(Projectile.Center, end, BossColors.Sirin * pulse, 2.5f);
			}
			return true;
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
			target.AddBuff(ModContent.BuffType<SorrowWeightBuff>(), 120);
	}
}

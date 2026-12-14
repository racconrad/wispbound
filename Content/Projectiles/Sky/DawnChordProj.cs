using Wispbound.Common.Vfx.Rays;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Content.Buffs.Sky;

namespace Wispbound.Content.Projectiles.Sky
{
	public class DawnChordProj : ModProjectile
	{
		private const int ActiveDuration = 28;
		private int Delay => Math.Max(42, (int)Projectile.ai[0]);
		private bool IsActive => Projectile.localAI[0] >= Delay;

		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 520;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
		}

		public override bool CanHitPlayer(Player target) => IsActive;

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.localAI[0]++;
			int t = (int)Projectile.localAI[0];

			if (t == Delay && !Main.dedServ) {
				BossAudio.Play(BossAudio.AlkonostChoirNote with { Pitch = 0.1f + Projectile.ai[1] * 0.12f }, Projectile.Center);
				for (int k = 0; k < 14; k++) {
					Vector2 pos = new Vector2(Projectile.Center.X + Main.rand.NextFloat(-12f, 12f),
						Projectile.Center.Y + Main.rand.NextFloat(-240f, 240f));
					VfxArt.SpawnDust(pos, new Vector2(0f, -2.2f), DustID.TintableDustLighted, BossColors.Alkonost, 1.35f);
				}
			}
			if (t < Delay && !Main.dedServ && t % 4 == 0) {
				Vector2 pos = new Vector2(Projectile.Center.X, Projectile.Center.Y + Main.rand.NextFloat(-240f, 240f));
				VfxArt.SpawnDust(pos, new Vector2(0f, -1.2f), DustID.TintableDustLighted, BossColors.Alkonost, 0.85f);
			}
			if (IsActive)
				Lighting.AddLight(Projectile.Center, 0.75f, 0.62f, 0.24f);
			if (t >= Delay + ActiveDuration)
				Projectile.Kill();
		}

		public override bool PreDraw(ref Color lightColor) {
			int t = (int)Projectile.localAI[0];
			Vector2 top = new Vector2(Projectile.Center.X, Projectile.position.Y) - Main.screenPosition;
			Vector2 bottom = top + new Vector2(0f, Projectile.height);

			if (!IsActive) {
				float p = Math.Clamp(t / (float)Delay, 0f, 1f);
				WarnLine.Draw(Main.spriteBatch, top, bottom, BossColors.Alkonost, 0.3f + 0.7f * p);
				if (t > Delay - 12) VfxArt.Line(Main.spriteBatch, top, bottom, BossColors.Alkonost, 6f, 0.5f);
				return false;
			}

			float fade = 1f - (t - Delay) / (float)ActiveDuration;
			RayVfx.Draw(Main.spriteBatch, top, bottom, BossColors.Alkonost, 28f * (0.65f + 0.35f * fade), fade, RayStyle.Fire, Projectile.whoAmI);
			ChoirVisuals.Sprite(Main.spriteBatch, "AlkonostSun", top, t * 0.04f, fade);
			ChoirVisuals.Sprite(Main.spriteBatch, "AlkonostSun", bottom, -t * 0.04f, fade);
			return false;
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(ModContent.BuffType<RaptureDazeBuff>(), 90);
		}
	}
}

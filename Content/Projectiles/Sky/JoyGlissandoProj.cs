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
	// Sweeping golden harmonic bar rising from below (or falling on a solo echo) with a wide musical rest gap.
	// ai[0] = gap offset from center X, ai[1] = direction (-1 rising, +1 falling), ai[2] = hold ticks.
	public class JoyGlissandoProj : ModProjectile
	{
		private const float HalfSpan = 420f;
		private const float GapHalf = 74f;
		private const float BarHalfH = 12f;
		private bool _grazed;

		public override string Texture => "Wispbound/Content/Projectiles/Sky/JoyNoteProj";

		private int HoldTicks => Math.Max(36, (int)Projectile.ai[2]);
		private bool Active => Projectile.localAI[0] >= HoldTicks;
		private float GapX => Projectile.Center.X + Projectile.ai[0];
		private float DirY => Projectile.ai[1] >= 0f ? 1f : -1f;

		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 1000;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 175;
		}

		public override bool CanHitPlayer(Player target) => Active;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (!Active) return false;
			float y = Projectile.Center.Y;
			if (targetHitbox.Bottom < y - BarHalfH || targetHitbox.Top > y + BarHalfH)
				return false;
			float leftEnd = GapX - GapHalf;
			float rightStart = GapX + GapHalf;
			bool hitsLeft = targetHitbox.Right > Projectile.Center.X - HalfSpan && targetHitbox.Left < leftEnd;
			bool hitsRight = targetHitbox.Right > rightStart && targetHitbox.Left < Projectile.Center.X + HalfSpan;
			return hitsLeft || hitsRight;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			int t = (int)Projectile.localAI[0];
			if (!Active) {
				Projectile.velocity = Vector2.Zero;
				if (!Main.dedServ && t % 5 == 0) {
					float x = Projectile.Center.X + Main.rand.NextFloat(-HalfSpan, HalfSpan);
					VfxArt.SpawnDust(new Vector2(x, Projectile.Center.Y), new Vector2(0f, DirY * 1.4f), DustID.TintableDustLighted, BossColors.Alkonost, 0.95f);
				}
				return;
			}
			if (t == HoldTicks)
				BossAudio.Play(BossAudio.AlkonostGlissando with { Pitch = DirY < 0f ? 0.15f : -0.15f }, Projectile.Center);

			Projectile.velocity = new Vector2(0f, DirY * 5.2f);
			Lighting.AddLight(Projectile.Center, 0.65f, 0.54f, 0.2f);

			if (!Main.dedServ && !_grazed) {
				Player local = Main.LocalPlayer;
				if (local.active && !local.dead && MathF.Abs(local.Center.Y - Projectile.Center.Y) < 42f
					&& MathF.Abs(local.Center.X - GapX) < GapHalf) {
					_grazed = true;
					local.AddBuff(ModContent.BuffType<JoyfulLiftBuff>(), 140);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			float y = Projectile.Center.Y - Main.screenPosition.Y;
			float leftX = Projectile.Center.X - HalfSpan - Main.screenPosition.X;
			float leftW = Math.Max(0f, GapX - GapHalf - (Projectile.Center.X - HalfSpan));
			float rightX = GapX + GapHalf - Main.screenPosition.X;
			float rightW = Math.Max(0f, Projectile.Center.X + HalfSpan - (GapX + GapHalf));

			int h = Active ? 16 : 3;
			float alpha = Active ? Math.Clamp(Projectile.timeLeft / 24f, 0f, 1f) * 0.85f
				: 0.25f + 0.45f * Math.Clamp(Projectile.localAI[0] / HoldTicks, 0f, 1f);
			Color bar = BossColors.Alkonost;
			foreach ((float x, float w) in new[] { (leftX, leftW), (rightX, rightW) }) {
				if (w <= 2f) continue;
				Vector2 from = new(x, y), to = new(x + w, y);
				if (Active) RayVfx.Draw(Main.spriteBatch, from, to, bar, h, alpha, RayStyle.Prism, Projectile.whoAmI);
				else WarnLine.Draw(Main.spriteBatch, from, to, bar, alpha + 0.3f);
			}
			// a star marks each edge of the safe lane
			if (Active)
				foreach (float edge in new[] { GapX - GapHalf, GapX + GapHalf })
					ChoirVisuals.Sprite(Main.spriteBatch, "AlkonostStar", new Vector2(edge - Main.screenPosition.X, y), Projectile.localAI[0] * 0.05f, alpha);
			return false;
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
			target.AddBuff(ModContent.BuffType<RaptureDazeBuff>(), 90);
	}
}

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
	// Suspended twilight bell (ai[0] == 0) that tolls out two low bass bars (ai[0] = -1/+1) rolling along the floor.
	// ai[1] = hold ticks on the bell, ai[2] = 1f when Sirin sings solo (golden bass echo).
	public class SorrowBellProj : ModProjectile
	{
		public override string Texture => "Wispbound/Content/Projectiles/Sky/SorrowDirgeProj";

		private bool IsBell => Projectile.ai[0] == 0f;
		private int HoldTicks => Math.Max(36, (int)Projectile.ai[1]);

		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 54;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 150;
		}

		public override bool CanHitPlayer(Player target) => !IsBell;

		public override void AI() {
			Projectile.localAI[0]++;
			int t = (int)Projectile.localAI[0];

			if (IsBell) {
				Projectile.velocity = Vector2.Zero;
				if (!Main.dedServ && t % 4 == 0) {
					Vector2 off = Main.rand.NextVector2CircularEdge(26f, 26f);
					VfxArt.SpawnDust(Projectile.Center + off, -off * 0.08f, DustID.TintableDustLighted, BossColors.Sirin, 1.05f);
				}
				if (t == HoldTicks) {
					BossAudio.Play(BossAudio.SirinBell with { Pitch = -0.15f }, Projectile.Center);
					if (Main.netMode != NetmodeID.MultiplayerClient) {
						float speed = Projectile.ai[2] >= 1f ? 7.2f : 5.8f;
						for (int dir = -1; dir <= 1; dir += 2) {
							int idx = Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center,
								new Vector2(dir * speed, 0f), Type, Projectile.damage, 0f, Main.myPlayer, dir, 0f, Projectile.ai[2]);
							if (idx >= 0 && idx < Main.maxProjectiles) {
								Main.projectile[idx].timeLeft = 105;
								Main.projectile[idx].netUpdate = true;
							}
						}
					}
					Projectile.Kill();
				}
				return;
			}

			Lighting.AddLight(Projectile.Center, 0.25f, 0.28f, 0.62f);
			if (!Main.dedServ && Main.rand.NextBool(2)) {
				Color c = Projectile.ai[2] >= 1f ? BossColors.Alkonost : BossColors.Sirin;
				VfxArt.SpawnDust(Projectile.Center + new Vector2(0f, Main.rand.NextFloat(-22f, 22f)), -Projectile.velocity * 0.12f, DustID.TintableDustLighted, c, 1.1f);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 pos = Projectile.Center - Main.screenPosition;
			if (IsBell) {
				float p = Math.Clamp(Projectile.localAI[0] / HoldTicks, 0f, 1f);
				Color warn = BossColors.Sirin;
				float span = 180f * p, strength = 0.25f + 0.55f * p;
				WarnLine.Draw(Main.spriteBatch, pos + new Vector2(-span, 22f), pos + new Vector2(span, 22f), warn, strength + 0.2f);
				VfxArt.Line(Main.spriteBatch, pos + new Vector2(0f, -14f), pos + new Vector2(0f, 14f), warn, 20f, strength);
				return false;
			}

			Color outer = Projectile.ai[2] >= 1f ? BossColors.Alkonost : BossColors.Sirin;
			float fade = Math.Clamp(Projectile.timeLeft / 18f, 0f, 1f);
			RayVfx.Draw(Main.spriteBatch, pos + new Vector2(0f, -27f), pos + new Vector2(0f, 27f), outer, 26f, fade, Projectile.ai[2] >= 1f ? RayStyle.Fire : RayStyle.Shadow, Projectile.whoAmI);
			ChoirVisuals.Crest(Main.spriteBatch, pos, Projectile.velocity.SafeNormalize(Vector2.UnitX), Projectile.ai[2] >= 1f, fade);
			return false;
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) =>
			target.AddBuff(ModContent.BuffType<SorrowWeightBuff>(), 140);
	}
}

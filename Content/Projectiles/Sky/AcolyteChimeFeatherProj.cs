using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky
{
	public class AcolyteChimeFeatherProj : ModProjectile
	{
		private bool IsPulse => Projectile.ai[0] >= 1f;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 80;
		}

		public override bool CanHitPlayer(Player target) => IsPulse || Projectile.ai[1] >= 12f;

		public override void AI() {
			Projectile.ai[1]++;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.34f, 0.14f);

			if (!IsPulse) {
				Projectile.velocity.X *= 0.95f;
				Projectile.velocity.Y = MathHelper.Lerp(Projectile.velocity.Y, -1.1f, 0.06f);
				Projectile.rotation = MathF.Sin(Projectile.ai[1] * 0.2f) * 0.45f;
				if (!Main.dedServ && Projectile.ai[1] > 28f && (int)Projectile.ai[1] % 5 == 0) {
					Vector2 off = Main.rand.NextVector2CircularEdge(18f, 18f);
					VfxArt.SpawnDust(Projectile.Center + off, -off * 0.08f, DustID.TintableDustLighted, BossColors.Alkonost, 0.95f);
				}
				if (Projectile.ai[1] >= 46f) {
					ChimeSplit();
					Projectile.Kill();
				}
				return;
			}

			Projectile.rotation = Projectile.velocity.ToRotation();
			if (!Main.dedServ && Main.rand.NextBool(2)) {
				VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.TintableDustLighted, BossColors.Alkonost, 0.9f);
			}
		}

		private void ChimeSplit() {
			if (!Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.4f, Volume = 0.45f }, Projectile.Center);
			if (Main.netMode == NetmodeID.MultiplayerClient) return;
			for (int dir = -1; dir <= 1; dir += 2) {
				int idx = Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center,
					new Vector2(dir * 6.2f, 0f), Projectile.type, Projectile.damage, 0f, Main.myPlayer, 1f);
				if (idx >= 0 && idx < Main.maxProjectiles) {
					Main.projectile[idx].timeLeft = 75;
					Main.projectile[idx].netUpdate = true;
				}
			}
		}
	}
}

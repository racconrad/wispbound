using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class VoidOrb : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.aiStyle = -1;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.light = 0.25f;
		}

		public override void AI() {
			if (Projectile.ai[0] == 1f && Projectile.timeLeft < 210) {
				int index = (int)Projectile.ai[1];
				if (index >= 0 && index < Main.maxPlayers && Main.player[index].active && !Main.player[index].dead) {
					Vector2 desired = (Main.player[index].Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 4.5f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.035f);
				}
			}
			Projectile.rotation += 0.06f;
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.12f, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
			}
		}
	}
}

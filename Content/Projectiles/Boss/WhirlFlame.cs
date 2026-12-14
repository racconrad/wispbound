using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Boss
{
	// A ball of violet lantern fire flung straight out by the whirling lantern; it leaves embers and a short trail.
	public class WhirlFlame : ModProjectile
	{
		public override string Texture => "Terraria/Images/Extra_98";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			NPCs.Boss.ElderFx.Glow(Projectile.Center, true, 0.7f);
			if (Main.dedServ || !VfxArt.Visible(Projectile.Center, 80f)) return;
			NPCs.Boss.ElderFx.Trail(Projectile.Center, Projectile.velocity, true, 1);
			if (Main.rand.NextBool(3))
				new SparkParticle(Projectile.Center, -Projectile.velocity * 0.2f + Main.rand.NextVector2Circular(1f, 1f),
					BossColors.ElderViolet, 0.7f, 20, 0.95f, -0.03f).Emit();
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 at = Projectile.Center - Main.screenPosition;
			float fade = Math.Min(1f, Projectile.timeLeft / 20f);
			WispFlame.Orb(Main.spriteBatch, Projectile.Center, 10f, BossColors.ElderViolet, fade);
			return false;
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Boss
{
	// Lantern fire, all code VFX: tongues of teal and violet flame. ai[0] = 0 burns on the ground where the
	// Lanternist walked; ai[0] = 1 is a flame flung from a howling skull, which falls and then burns.
	public class LanternFlame : ModProjectile
	{
		private const int Life = 160;
		private static readonly Color Teal = BossColors.ElderTeal, Violet = BossColors.ElderViolet;

		public override string Texture => "Terraria/Images/Extra_98";

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 34;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Life;
		}

		public override void AI() {
			if (Projectile.ai[2] == 1f && Projectile.localAI[1]++ == 0f) Projectile.timeLeft = 70;
			if (Projectile.ai[0] == 1f) {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 9f);
				if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height + 4)) {
					Projectile.ai[0] = 0f;
				}
			}
			else {
				Projectile.velocity = Vector2.Zero;
			}
			Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.9f);
			if (Main.dedServ || !VfxArt.Visible(Projectile.Center, 100f)) return;
			float life = Math.Min(1f, Projectile.timeLeft / 30f);
			bool second = NPCs.Boss.ElderFx.SecondPhase();
			// a living fire: tongues of real flame, rising and flickering, and a light that breathes
			NPCs.Boss.ElderFx.Burn(Projectile.Bottom + new Vector2(0f, -4f), Vector2.Zero, second, 2.1f * life, 3, 14f, 2.6f);
			NPCs.Boss.ElderFx.Glow(Projectile.Center, second, 1.2f * life);
			if (Projectile.localAI[0]++ == 0f) NPCs.Boss.ElderFx.Blast(Projectile.Bottom, second, 0.6f);
			// embers lift off the fire and drift, some of them cold teal, some violet
			for (int i = 0; i < 2; i++)
				new SparkParticle(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-12f, 12f), -4f),
					new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), -Main.rand.NextFloat(1.5f, 4f)), Main.rand.NextBool() ? Teal : Violet,
					Main.rand.NextFloat(0.6f, 1f) * life, 30, 0.97f, -0.03f).Emit();
			if (Main.rand.NextBool(2))
				new GlowParticle(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-10f, 10f), -8f), new Vector2(0f, -Main.rand.NextFloat(0.8f, 1.8f)),
					Main.rand.NextBool() ? Teal : Violet, Main.rand.NextFloat(0.5f, 0.9f) * life, 26).Emit();
		}

		public override bool PreDraw(ref Color lightColor) {
			float life = Math.Min(1f, Projectile.timeLeft / 30f) * Math.Min(1f, (Life - Projectile.timeLeft) / 8f + 0.2f);
			Vector2 foot = Projectile.Bottom - Main.screenPosition;
			float t = (float)Main.GameUpdateCount * 0.3f + Projectile.whoAmI * 1.3f;
			float breathe = 1f + 0.15f * MathF.Sin(t);
			Color fire = NPCs.Boss.ElderFx.SecondPhase() ? Violet : Teal;
			if (Projectile.ai[0] == 1f)
				WispFlame.Orb(Main.spriteBatch, Projectile.Center, 11f * breathe, fire, life);
			else
				WispFlame.Draw(Main.spriteBatch, foot + Main.screenPosition, fire, 1.6f * breathe, Projectile.whoAmI, life);
			return false;
		}
	}
}

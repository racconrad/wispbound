using Wispbound.Common.Vfx.Rays;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// ai[0]: style, ai[1]: warning ticks, ai[2]: length; velocity is the unit direction from the origin.
	public class BossLine : ModProjectile
	{
		public static class Style
		{
			public const int Gel = 0, Gaze = 1, Bone = 2;
		}

		private const int ActiveTicks = 14;

		private LineStyle Look => BossStyles.Lines[(int)Projectile.ai[0]];
		private bool Armed => Projectile.localAI[0] > Projectile.ai[1];
		private Vector2 Tip => Projectile.Center + Projectile.velocity * Projectile.ai[2];
		private float Thickness => Look.Thickness;

		internal bool ParticleReady => Armed;
		internal Vector2 ParticleEnd => Tip;
		internal float ParticleStrength => 1f - (Projectile.localAI[0] - Projectile.ai[1]) / ActiveTicks;

		public override string Texture => "Terraria/Images/Extra_98";

		public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 5200;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Armed ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float unused = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Tip,
				Thickness, ref unused);
		}

		public override void AI() {
			int age = (int)++Projectile.localAI[0];
			if (age == (int)Projectile.ai[1] + 1)
			{
				SoundEngine.PlaySound(Look.Sound with { Volume = 0.6f }, Projectile.Center);
				if (!Main.dedServ) ImpactVfx.Burst(Projectile.Center, Look.Color, Projectile.ai[2] > 400f ? 0.6f : 1f);
			}
			else if (age <= Projectile.ai[1] && !Main.dedServ) Gather(age / Math.Max(1f, Projectile.ai[1]));
			if (age >= Projectile.ai[1] + ActiveTicks) Projectile.Kill();
		}

		// Loose sparks rush along the path, thicker as it is about to fire.
		private void Gather(float charge) {
			float middle = Vector2.Dot(Main.screenPosition + new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f - Projectile.Center, Projectile.velocity);
			for (int i = 0; i < 1 + (int)(charge * 4f); i++) {
				float along = middle + Main.rand.NextFloat(-1100f, 1100f);
				if (along < 0f || along > Projectile.ai[2]) continue;
				Vector2 at = Projectile.Center + Projectile.velocity * along + Main.rand.NextVector2Circular(Thickness, Thickness) * (0.9f - 0.6f * charge);
				if (VfxArt.Visible(at, 40f))
					new SparkParticle(at, Projectile.velocity * Main.rand.NextFloat(4f, 10f), Look.Color, 0.7f + charge * 0.6f, 14, 0.96f).Emit();
			}
		}

		// Soft bands only, with both ends off screen: no hard edge anywhere.
		public override bool PreDraw(ref Color lightColor) {
			Vector2 from = Projectile.Center - Main.screenPosition, to = Tip - Main.screenPosition;
			if (!Armed) {
				RayWarning.Draw(Main.spriteBatch, from, to, Look.Color, Thickness, Projectile.localAI[0] / Math.Max(1f, Projectile.ai[1]));
				return false;
			}
			float fade = ParticleStrength;
			float pulse = 1f + 0.08f * MathF.Sin(Projectile.localAI[0] * 1.7f);
			VfxArt.Line(Main.spriteBatch, from, to, Look.Color, Thickness * 3.2f * pulse, 0.35f * fade);
			VfxArt.Line(Main.spriteBatch, from, to, Look.Color, Thickness * 1.5f * pulse, fade);
			VfxArt.Line(Main.spriteBatch, from, to, Color.White, Thickness * 0.55f * fade, fade);
			if (Look.Sprite > 0) DrawSprites(fade, Look.Sprite);
			if ((int)Projectile.ai[0] == BossStyles.InkLine)
				VfxSheet.Oracle.DrawTiled(Main.spriteBatch, (int)FxRow.Ground * 6 + 3, Projectile.Center, Projectile.velocity.ToRotation(),
					Projectile.ai[2], Color.White * fade, margin: 28);
			return false;
		}

		private void DrawSprites(float fade, int id) {
			Main.instance.LoadProjectile(id);
			Texture2D sprite = TextureAssets.Projectile[id].Value;
            int frames = Math.Max(1, Main.projFrames[id]);
            Rectangle frame = sprite.Frame(1, frames, 0, (int)(Main.GameUpdateCount / 5 % (ulong)frames));
            float spacing = Math.Max(8f, Math.Max(frame.Width, Projectile.ai[2] / 96f));
            float margin = Math.Max(frame.Width, frame.Height) * 0.5f;
            for (float d = margin; d < Projectile.ai[2] - margin; d += spacing)
                Main.spriteBatch.Draw(sprite, Projectile.Center + Projectile.velocity * d - Main.screenPosition, frame, Color.White * (fade * 0.65f),
                    Projectile.velocity.ToRotation(), frame.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		}
	}
}

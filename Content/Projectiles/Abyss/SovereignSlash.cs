using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss
{
	// A wave of the sword's magic: a crescent that flies point-first and leaves fading cuts behind. ai[0] is its size, ai[1] bends its path.
	public class SovereignSlash : SovereignAttackProjectile
	{
		private const float Radius = 40f;
		private const float Spread = 0.95f;
		private const int Warm = 20;
		protected override int Life => 150 + Warm;
		private int Flight => Age - Warm;
		private float Size => Projectile.ai[0] <= 0f ? 1f : Projectile.ai[0];

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.tileCollide = true;
		}

		public override bool ShouldUpdatePosition() => Age >= Warm;

		public override bool? CanDamage() => Age >= Warm ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float facing = Projectile.velocity.ToRotation();
			Vector2 center = Projectile.Center - facing.ToRotationVector2() * Radius * Size;
			for (int k = -2; k <= 2; k++) {
				Vector2 point = center + (facing + k * Spread * 0.45f).ToRotationVector2() * Radius * Size;
				Vector2 nearest = Vector2.Clamp(point, targetHitbox.TopLeft(), targetHitbox.BottomRight());
				if (Vector2.DistanceSquared(point, nearest) < MathF.Pow(11f * Size, 2f))
					return true;
			}
			return false;
		}

		protected override void Behave() {
			if (Age < Warm)
				return;
			Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[1]);
			if (Main.dedServ)
				return;
			float facing = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.15f * Size, 0.5f * Size, 0.65f * Size);
			if (Flight % 3 == 0)
				SovereignFx.Slash(Projectile.Center - facing.ToRotationVector2() * Radius * Size, facing, Radius * Size, Spread, 14, 9f * Size);
			// Soft trail shed from the crescent's edge; a spread of the arc keeps it from reading as two points.
			Vector2 edge = Projectile.Center - facing.ToRotationVector2() * Radius * Size
				+ (facing + Main.rand.NextFloat(-Spread, Spread)).ToRotationVector2() * Radius * Size;
			if (Flight % 2 == 0)
				new GlowParticle(edge, -Projectile.velocity * 0.1f + Main.rand.NextVector2Circular(0.4f, 0.4f), SovereignFx.Cyan * 0.6f, 0.5f, 20).Emit();
			if (Flight % 4 == 0)
				new SparkParticle(edge, -Projectile.velocity * 0.15f, SovereignFx.Pale * 0.7f, 0.6f, 14, 0.9f).Emit();
		}

		private void DrawWarmUp() {
			float facing = Projectile.velocity.ToRotation(), size = Size, progress = Age / (float)Warm;
			Vector2 center = Projectile.Center - facing.ToRotationVector2() * Radius * size;
			PixelLayer.Submit((batch, screen) =>
				SovereignArc.Draw(batch, center - screen, facing, Radius * size, Spread, 15f * size, SovereignFx.Cyan, progress * 0.25f));
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Age < Warm) {
				DrawWarmUp();
				return false;
			}
			float facing = Projectile.velocity.ToRotation();
			float fade = Math.Min(1f, Flight / 5f) * Math.Min(1f, (Life - Age) / 12f);
			Vector2 arcCenter = Projectile.Center - facing.ToRotationVector2() * Radius * Size;
			float size = Size;
			PixelLayer.Submit((batch, screen) =>
				SovereignArc.Draw(batch, arcCenter - screen, facing, Radius * size, Spread, 15f * size, SovereignFx.Cyan, fade * 0.6f));
			return false;
		}

		public override void OnKill(int timeLeft) {
			if (Main.dedServ)
				return;
			for (int i = 0; i < 6; i++)
				new SparkParticle(Projectile.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(2f, 5f), SovereignFx.Cyan, 0.8f, 18).Emit();
		}
	}
}

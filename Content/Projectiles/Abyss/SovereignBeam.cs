using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss
{
	// The gaze: a thin ray from an eye that gathers light, shows where it will cut, then fires and stops at the first wall.
	// ai[0] is its angle, ai[1] how far it turns each tick, ai[2] the firing piece + 1 (0: none), which it stays attached to.
	public class SovereignBeam : SovereignAttackProjectile
	{
		private const float Reach = 1300f;
		private const int Warm = 40, Fire = 34;
		protected override int Life => Warm + Fire;
		private float length = Reach;
	private Vector2 offset;
	private bool attached;
		private float Angle => Projectile.ai[0] + Projectile.ai[1] * (Age - Warm);
		private float Fade => System.Math.Min(1f, (Age - Warm) / 6f) * System.Math.Min(1f, (Life - Age) / 10f);
		private float Charge => System.Math.Clamp(Age / (float)Warm, 0f, 1f);

		internal bool ParticleReady => Age >= Warm;
		internal Vector2 ParticleEnd => Projectile.Center + Angle.ToRotationVector2() * length;
		internal float ParticleStrength => Fade;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 10;
			Projectile.height = 10;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Age >= Warm ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
				Projectile.Center + Angle.ToRotationVector2() * length, 14f, ref point);
		}

		protected override void Behave() {
			Follow();
			length = SovereignWorld.RayLength(Projectile.Center, Angle, Reach);
			if (Main.dedServ)
				return;
			Vector2 dir = Angle.ToRotationVector2();
			if (Age < Warm) {
				for (int i = 0; i < 2; i++)
					SovereignFx.Gather(Projectile.Center, 70f * (1f - Charge) + 12f, i == 0 ? SovereignFx.Pale : SovereignFx.Cyan);
				Lighting.AddLight(Projectile.Center, 0.2f * Charge, 0.5f * Charge, 0.65f * Charge);
				return;
			}
			if (Age == Warm)
				Discharge(dir);
			for (int i = 0; i < 3; i++)
				new SparkParticle(Projectile.Center + dir * Main.rand.NextFloat(40f, length), Main.rand.NextVector2Circular(1.5f, 1.5f),
					i == 0 ? SovereignFx.Pale : SovereignFx.Cyan, 0.8f, 12).Emit();
			if (Age % 3 == 0)
				new GlowParticle(Projectile.Center, dir * 1.5f + Main.rand.NextVector2Circular(1f, 1f), SovereignFx.Cyan, 0.9f, 14).Emit();
			if (length < Reach)
				new SparkParticle(Projectile.Center + dir * length, -dir * Main.rand.NextFloat(1f, 4f) + Main.rand.NextVector2Circular(3f, 3f),
					SovereignFx.Pale, 0.8f, 16, 0.92f, 0.1f).Emit();
			Lighting.AddLight(Projectile.Center + dir * System.Math.Min(300f, length), 0.2f, 0.6f, 0.8f);
		}

		private void Follow() {
			int index = (int)Projectile.ai[2] - 1;
			if (index < 0 || index >= Main.maxNPCs) return;
			NPC source = Main.npc[index];
			if (!source.active) return;
			if (!attached) {
				offset = Projectile.Center - source.Center;
				attached = true;
			}
			Projectile.Center = source.Center + offset;
		}

		// The eye opens: a ring, a flare and a spray of sparks along the way the ray will go.
		private void Discharge(Vector2 dir) {
			SovereignFx.Cue(Projectile.Center, 60f);
			BossAudio.Play(BossAudio.SovereignBeam, Projectile.Center);
			new RingParticle(Projectile.Center, SovereignFx.Cyan, 6f, 70f, 16).Emit();
			for (int i = 0; i < 8; i++)
				new SparkParticle(Projectile.Center, (dir.ToRotation() + Main.rand.NextFloat(-0.5f, 0.5f)).ToRotationVector2() * Main.rand.NextFloat(4f, 10f),
					SovereignFx.Pale, 0.9f, 18, 0.93f).Emit();
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Age < Warm) {
				DrawGuides();
				return false;
			}
			DrawRay(Projectile.Center - Main.screenPosition, Angle, length, Fade);
			return false;
		}

		// One unbroken ray: a wide faint glow, a solid cyan body and a white core, all pulsing together; a burst of light
		// at the eye and a hot spot where it meets the wall.
		private void DrawRay(Vector2 from, float angle, float length, float strength) {
			Texture2D pixel = Terraria.GameContent.TextureAssets.MagicPixel.Value;
			Rectangle one = new(0, 0, 1, 1);
			float pulse = 1f + 0.12f * System.MathF.Sin(Age * 0.9f);
			void Band(float width, Color color) =>
				Main.spriteBatch.Draw(pixel, from, one, color * strength, angle, new Vector2(0f, 0.5f), new Vector2(length, width * pulse), SpriteEffects.None, 0f);
			Band(26f, SovereignFx.Cyan with { A = 0 } * 0.18f);
			Band(14f, SovereignFx.Cyan with { A = 0 } * 0.55f);
			Band(8f, SovereignFx.Cyan with { A = 0 });
			Band(3f, Color.White with { A = 0 });
			Vector2 end = from + angle.ToRotationVector2() * length;
			Common.Vfx.VfxTextures.Bloom(Main.spriteBatch, from, SovereignFx.Pale, 34f * pulse, 0.7f * strength);
			if (length < Reach) Common.Vfx.VfxTextures.Bloom(Main.spriteBatch, end, SovereignFx.Cyan, 28f * pulse, 0.6f * strength);
		}

		// Where the ray starts and, if it sweeps, what it will cross on the way, each stopping at the wall it would hit.
		private void DrawGuides() {
			Vector2 origin = Projectile.Center;
			float first = Projectile.ai[0], sweep = Projectile.ai[1] * (Fire - 1);
			void Warn(float angle, float strength) {
				Vector2 end = origin + angle.ToRotationVector2() * SovereignWorld.RayLength(origin, angle, Reach);
				RayWarning.Draw(Main.spriteBatch, origin - Main.screenPosition, end - Main.screenPosition, SovereignFx.Cyan, 14f, Charge * strength);
			}
			Warn(first, 1f);
			if (System.Math.Abs(sweep) > 0.001f) {
				Warn(first + sweep * 0.5f, 0.45f);
				Warn(first + sweep, 0.65f);
			}
			float charge = Charge, age = Age;
			PixelLayer.Submit((batch, screen) => SovereignFx.Star(batch, origin - screen, age * 0.25f, 10f + 44f * charge, SovereignFx.Pale));
		}
	}
}

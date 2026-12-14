using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss
{
	// A crack opens in the floor, gathers light, and bursts upward in a narrow column of crystal. ai[0] is the warning in ticks.
	public class SovereignFissure : SovereignAttackProjectile
	{
		public const int Height = 128;
		private const int Burst = 12, Fade = 14;
		protected override int Life => 160;
		private int Warning => (int)Projectile.ai[0];

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 36;
			Projectile.height = Height;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Age >= Warning && Age < Warning + Burst ? null : false;

		protected override void Behave() {
			if (Age >= Warning + Burst + Fade) {
				Projectile.Kill();
				return;
			}
			if (Main.dedServ)
				return;
			Vector2 floor = Projectile.Bottom;
			if (Age == 0)
				GroundCrack.Open(floor, SovereignFx.Cyan);
			if (Age < Warning)
				Gather(floor, Age / (float)Math.Max(1, Warning));
			else if (Age == Warning)
				Erupt(floor);
		}

		// The closer the burst, the thicker the motes climbing out of the crack.
		private void Gather(Vector2 floor, float near) {
			Lighting.AddLight(floor, SovereignFx.Cyan.ToVector3() * near);
			if (Age % (near > 0.65f ? 1 : 4) != 0)
				return;
			new RoundGlowParticle(floor + new Vector2(Main.rand.NextFloat(-22f, 22f), 0f),
				new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.2f + 2.4f * near)), SovereignFx.Cyan, 0.4f + 0.5f * near, 24, 0.96f).Emit();
		}

		private void Erupt(Vector2 floor) {
			BossAudio.Play(BossAudio.SovereignStab with { Volume = 0.45f, Pitch = 0.35f }, floor);
			VfxShake.Cue(floor);
			SovereignFx.Terrain(floor, 3);
			new RoundGlowParticle(floor, Vector2.Zero, SovereignFx.Pale, 2.2f, 12).Emit();
			for (int i = 0; i < 7; i++)
				new SheetParticle(VfxSheet.Crystal, Main.rand.Next(VfxSheet.Crystal.Frames), 1, floor + new Vector2(Main.rand.NextFloat(-16f, 16f), -6f),
					new Vector2(Main.rand.NextFloat(-1.6f, 1.6f), -Main.rand.NextFloat(6f, 12f)), Main.rand.NextFloat(6.28f), 34, Color.White, 0.97f, 0.35f).Emit();
			for (int i = 0; i < 12; i++)
				new SparkParticle(floor + new Vector2(Main.rand.NextFloat(-14f, 14f), 0f),
					new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(5f, 15f)), i % 3 == 0 ? SovereignFx.Pale : SovereignFx.Cyan, 0.9f, 22, 0.92f).Emit();
		}

		public override bool PreDraw(ref Color lightColor) {
			int t = Age - Warning;
			if (t < 0)
				return false;
			float rise = Math.Min(1f, (t + 1) / 4f);
			float alpha = t < Burst ? 1f : Math.Max(0f, 1f - (t - Burst) / (float)Fade);
			Color color = SovereignFx.Cyan with { A = 0 } * alpha;
			VfxSheet.Beam.DrawTiled(Main.spriteBatch, t / 3 % VfxSheet.Beam.Frames, Projectile.Bottom, -MathHelper.PiOver2, Height * rise, color);
			return false;
		}
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Boss
{
	// The set-down lantern flares and burns everything near it.
	public class LanternPulse : ModProjectile
	{
		private const int Radius = 130, Life = 24;

		public override string Texture => "Terraria/Images/Extra_98";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = Radius * 2;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = Life;
		}

		public override bool? CanDamage() => Projectile.timeLeft > Life - 8 ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
			Vector2.DistanceSquared(targetHitbox.Center.ToVector2(), Projectile.Center) < Radius * Radius;

		public override void AI() {
			if (Projectile.localAI[0]++ != 0f || Main.dedServ) return;
			SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.2f, Volume = 0.7f }, Projectile.Center);
			bool second = NPCs.Boss.ElderFx.SecondPhase();
			{
				// A circle of ghost-fire orbs rising off the edge of the blast.
				for (int i = 0; i < 18; i++) {
					Vector2 edge = (i * MathHelper.TwoPi / 18f).ToRotationVector2();
					WispFlame.Emit(Projectile.Center + edge * Radius, edge * 1.2f, i % 3 == 0 ? (second ? BossColors.ElderTeal : BossColors.ElderViolet) : (second ? BossColors.ElderViolet : BossColors.ElderTeal), 1.2f, 1, 4f);
				}
			}
			NPCs.Boss.ElderFx.Blast(Projectile.Center, second, 1.5f);
			new RingParticle(Projectile.Center, BossColors.ElderTeal, 10f, Radius, 22).Emit();
			new RingParticle(Projectile.Center, BossColors.ElderViolet, 6f, Radius * 0.7f, 18).Emit();
			for (int i = 0; i < 14; i++)
				new SparkParticle(Projectile.Center, Main.rand.NextVector2CircularEdge(9f, 9f), new Color(140, 240, 240), 1f, 20).Emit();
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}

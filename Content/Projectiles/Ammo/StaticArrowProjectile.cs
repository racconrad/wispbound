using Terraria;
using Terraria.ID;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public class StaticArrowProjectile : ResonantArrowProjectile
	{
		public override Mark Mark => Mark.Static;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.penetrate = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.dedServ) return;
			for (int i = 0; i < 5; i++) {
				Dust spark = Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Main.rand.NextVector2Circular(2f, 2f));
				spark.noGravity = true;
			}
		}
	}
}

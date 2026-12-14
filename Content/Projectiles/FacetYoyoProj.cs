using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	public class FacetYoyoProj : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Shard;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 8f;
			ProjectileID.Sets.YoyosMaximumRange[Type] = 220f;
			ProjectileID.Sets.YoyosTopSpeed[Type] = 12f;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.aiStyle = ProjAIStyleID.Yoyo;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = -1;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer || !Main.rand.NextBool(4))
				return;
			Vector2 velocity = Vector2.UnitY.RotatedBy(Main.rand.NextFloat(MathHelper.TwoPi)) * 6f;
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity * (i == 0 ? 1f : -1f),
					ModContent.ProjectileType<ShardBurst>(), System.Math.Max(1, Projectile.damage / 2), 1f, Projectile.owner, ai0: 1f);
			}
		}
	}
}

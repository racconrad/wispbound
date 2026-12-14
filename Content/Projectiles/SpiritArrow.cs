using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles
{
	// Arrow that starts straight, then bends toward the closest enemy.
	public class SpiritArrow : ModProjectile
	{
		private const int HomingDelay = 10;
		private const float HomingRange = 220f;
		private const float MaxTurn = 0.052f; // ~3 degrees per tick

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.arrow = true;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 240;
			Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > HomingDelay) {
				NPC target = FindTarget();
				if (target != null) {
					float speed = Projectile.velocity.Length();
					Projectile.velocity = Projectile.velocity.ToRotation()
						.AngleTowards(Projectile.AngleTo(target.Center), MaxTurn)
						.ToRotationVector2() * speed;
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, 0.15f, 0.35f, 0.4f);
			}
		}

		private NPC FindTarget() {
			NPC best = null;
			float bestDist = HomingRange * HomingRange;
			foreach (NPC n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy(Projectile)) {
					continue;
				}
				float dist = Vector2.DistanceSquared(n.Center, Projectile.Center);
				if (dist < bestDist) {
					bestDist = dist;
					best = n;
				}
			}
			return best;
		}

		public override void OnKill(int timeLeft) {
			Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
		}
	}
}

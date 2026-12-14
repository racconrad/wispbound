using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class FaeMote : ModProjectile
	{
		private const float HomingRange = 280f;
		private const int MaxBounces = 3;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 240;
			Projectile.ignoreWater = true;
			Projectile.light = 0.4f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.rotation += 0.3f;

			NPC target = FindTarget();
			if (target != null) {
				float speed = Projectile.velocity.Length();
				Projectile.velocity = Projectile.velocity.ToRotation()
					.AngleTowards(Projectile.AngleTo(target.Center), 0.07f)
					.ToRotationVector2() * speed;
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

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[1]++;
			if (Projectile.ai[1] > MaxBounces) {
				return true;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y;
			}
			SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
			return false;
		}

		public override void OnKill(int timeLeft) {
			if (Main.dedServ)
				return;
			for (int i = 0; i < 8; i++) {
				VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(1.5f, 1.5f),
					DustID.TintableDustLighted, new Color(255, 156, 240), 1f, ambient: false);
			}
		}
	}
}

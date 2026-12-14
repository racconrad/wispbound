using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public class WispArrowProjectile : ResonantArrowProjectile
	{
		public override Mark Mark => Mark.Haunt;

		public override void AI() {
			base.AI();
			int age = (int)Projectile.ai[0];
			if (age < 30) return;
			if (Main.myPlayer == Projectile.owner && age % 6 == 0) {
				int target = FindTarget();
				if (Projectile.ai[1] != target) {
					Projectile.ai[1] = target;
					Projectile.netUpdate = true;
				}
			}

			int index = (int)Projectile.ai[1] - 1;
			if (index < 0 || index >= Main.maxNPCs || !Main.npc[index].CanBeChasedBy(Projectile)) return;
			float speed = Projectile.velocity.Length();
			float heading = Projectile.velocity.ToRotation().AngleTowards(Projectile.AngleTo(Main.npc[index].Center), 0.032f);
			Projectile.velocity = heading.ToRotationVector2() * speed;
			Projectile.rotation = heading + MathHelper.PiOver2;
		}

		private int FindTarget() {
			float bestDistance = 180f * 180f;
			int target = 0;
			foreach (NPC npc in Main.ActiveNPCs) {
				Vector2 delta = npc.Center - Projectile.Center;
				float distance = delta.LengthSquared();
				if (distance >= bestDistance || !npc.CanBeChasedBy(Projectile)
					|| Vector2.Dot(delta, Projectile.velocity) <= 0f
					|| !Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1)) continue;

				bestDistance = distance;
				target = npc.whoAmI + 1;
			}
			return target;
		}
	}
}

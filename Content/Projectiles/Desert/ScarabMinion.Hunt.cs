using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles.Desert;

public partial class ScarabMinion
{
	private void FlyToOwner(Player owner) {
		Vector2 goal = owner.Center + new Vector2(-owner.direction * 36f, -24f);
		Vector2 desired = (goal - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f;
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.2f);
	}

	private void UpdateReturnState(Player owner, NPC target) {
		float ownerDistSq = Vector2.DistanceSquared(Projectile.Center, owner.Center);
		if (ownerDistSq > 1400f * 1400f) {
			Projectile.Center = owner.Center;
			Projectile.velocity = Vector2.Zero;
			State = Roll;
			Projectile.netUpdate = true;
			return;
		}

		float leash = target != null ? 960f : 480f;
		if (State != Return && ownerDistSq > leash * leash) {
			State = Return;
			Projectile.netUpdate = true;
		}
		else if (State == Return && ownerDistSq < 64f * 64f && !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height)) {
			State = Roll;
			Projectile.netUpdate = true;
		}
	}

	private NPC PickTarget(Player owner) {
		if (owner.HasMinionAttackTargetNPC) {
			NPC forced = Main.npc[owner.MinionAttackTargetNPC];
			if (CanTarget(forced, owner))
				return forced;
		}

		NPC best = null;
		float bestDistSq = DetectRange * DetectRange;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!CanTarget(npc, owner))
				continue;
			float distSq = Vector2.DistanceSquared(npc.Center, Projectile.Center);
			if (distSq < bestDistSq) {
				bestDistSq = distSq;
				best = npc;
			}
		}
		return best;
	}

	private bool CanTarget(NPC npc, Player owner) => npc.CanBeChasedBy(Projectile)
		&& Vector2.DistanceSquared(npc.Center, Projectile.Center) < DetectRange * DetectRange
		&& Vector2.DistanceSquared(npc.Center, owner.Center) < 900f * 900f
		&& Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1);
}

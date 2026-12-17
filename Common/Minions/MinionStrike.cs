using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Minions;

// The forceful attack: every minion does its trick at the nearest enemy.
internal static class MinionStrike
{
	private const float Reach = 700f;

	public static bool Do(Player player) {
		bool obeyed = false, frog = false;
		foreach (Projectile minion in Main.ActiveProjectiles) {
			if (minion.owner != player.whoAmI || !OrderTricks.Table.TryGetValue(minion.type, out Trick trick)) continue;
			NPC target = Nearest(minion, minion.Center, Reach);
			if (target == null) continue;
			Fire(player, minion, trick, minion.DirectionTo(target.Center) * trick.Speed);
			obeyed = true;
			frog |= minion.type == ProjectileID.VampireFrog;
		}
		// Once per order, however many frogs there are.
		if (frog) player.Heal(OrderRules.FrogHeal);
		return obeyed;
	}

	public static NPC Nearest(Projectile from, Vector2 around, float reach) {
		NPC best = null;
		float near = reach * reach;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = Vector2.DistanceSquared(around, npc.Center);
			if (distance < near && npc.CanBeChasedBy(from)) (best, near) = (npc, distance);
		}
		return best;
	}

	private static void Fire(Player player, Projectile minion, Trick trick, Vector2 aim) {
		// A trap sits on the ground: from its middle the shot would die at once.
		Vector2 from = minion.sentry ? minion.Top - new Vector2(0f, 8f) : minion.Center;
		for (int i = 0; i < trick.Count; i++) {
			float turn = trick.Count == 1 ? 0f : trick.Spread * (i / (float)(trick.Count - 1) - 0.5f);
			Projectile shot = Projectile.NewProjectileDirect(minion.GetSource_FromThis(), from, aim.RotatedBy(turn),
				trick.Shot, OrderRules.ShotDamage(minion.damage, trick.Count), minion.knockBack, player.whoAmI);
			(shot.friendly, shot.hostile, shot.DamageType, shot.penetrate) = (true, false, DamageClass.Summon, 1);
			shot.GetGlobalProjectile<OrderShot>().Ordered = true;
			shot.netUpdate = true;
		}
	}
}

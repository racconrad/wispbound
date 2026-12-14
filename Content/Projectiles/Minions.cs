using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles;

/// <summary>What every minion does the same way: living off its buff and choosing whom to attack.</summary>
internal static class Minions
{
	/// <summary>Refreshes the minion while its buff lasts. False, and gone, when the owner is.</summary>
	public static bool Keep(Projectile minion, int buff) {
		Player owner = Main.player[minion.owner];
		if (!owner.active || owner.dead) {
			owner.ClearBuff(buff);
			minion.Kill();
			return false;
		}
		if (owner.HasBuff(buff))
			minion.timeLeft = 2;
		return true;
	}

	/// <summary>
	/// The enemy the owner points at, if it is within `leash` of them; else the nearest one to `from` within `range`.
	/// `also` narrows the second choice only.
	/// </summary>
	public static NPC Target(Projectile minion, Vector2 from, float range, float leash, Func<NPC, bool> also = null) {
		NPC marked = minion.OwnerMinionAttackTargetNPC;
		if (marked != null && marked.CanBeChasedBy(minion) && marked.Distance(Main.player[minion.owner].Center) < leash)
			return marked;
		NPC best = null;
		float nearest = range;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(from);
			if (distance >= nearest || !npc.CanBeChasedBy(minion) || also != null && !also(npc))
				continue;
			nearest = distance;
			best = npc;
		}
		return best;
	}
}

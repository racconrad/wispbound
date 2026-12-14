using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Common.Moon;

// The blow of Plenitude, one shape per class. Runs on the wielder's own client.
internal static class MoonStrikes
{
	private const float Aim = 700f, Blast = 180f, Around = 360f, Sight = 1200f, DartSpeed = 12f;
	private const int Darts = 10;

	// False when there is nothing to strike; at is where the pillar stands.
	internal static bool Release(Player player, MoonStyle style, int damage, out Vector2 at) {
		at = player.Center;
		if (damage <= 0) return false;
		if (style == MoonStyle.Melee) {
			if (Nearest(player.Center, Around) == null) return false;
			Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero,
				ModContent.ProjectileType<MoonSigilBurstProj>(), damage, 6f, player.whoAmI, 0f, (int)Blessing.Fullness);
			return true;
		}
		NPC target = Nearest(Main.MouseWorld, Aim);
		if (style != MoonStyle.Magic) target ??= Nearest(player.Center, Sight);
		if (target == null) return false;
		if (style == MoonStyle.Magic) {
			at = target.Bottom;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.CanBeChasedBy() && npc.Distance(target.Center) <= Blast)
					player.ApplyDamageToNPC(npc, damage, 4f, player.direction, false);
			return true;
		}
		Volley(player, style, damage, target);
		return true;
	}

	// The shots leave from the wielder, or from each minion when a summoner calls them.
	private static void Volley(Player player, MoonStyle style, int damage, NPC target) {
		List<Vector2> from = new();
		if (style == MoonStyle.Summon)
			foreach (Projectile p in Main.ActiveProjectiles)
				if (p.owner == player.whoAmI && (p.minion || p.sentry) && from.Count < Darts) from.Add(p.Center);
		if (from.Count == 0)
			for (int i = 0; i < Darts; i++) from.Add(player.Center);
		for (int i = 0; i < from.Count; i++) {
			Vector2 away = (i * MathHelper.TwoPi / from.Count).ToRotationVector2() * DartSpeed;
			Projectile.NewProjectile(player.GetSource_FromThis(), from[i], away, ModContent.ProjectileType<MoonVolleyProj>(),
				Math.Max(1, damage / from.Count), 3f, player.whoAmI, target.whoAmI, (int)Blessing.Fullness);
		}
	}

	private static NPC Nearest(Vector2 point, float reach) {
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(point) <= reach && (best == null || npc.Distance(point) < best.Distance(point)))
				best = npc;
		return best;
	}
}

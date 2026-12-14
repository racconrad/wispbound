using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Storm;

// The raiju turns to lightning and zigzags between enemies. From level 2 every third attack ends in a
// thunderbolt, from 3 it leaps further and forks at each hit, from 4 the thunder falls on all it touched.
public partial class RaijuMinion
{
	private const float BranchRange = 260f;
	private const int AttacksPerThunder = 3;
	private const float Range = 600f;
	private const float HopRange = 420f;
	private const float LeapSpeed = 24f;

	private int RestTicks => 45 - 7 * (Form - 1);
	private int Hops => Form >= 3 ? 5 : 3;

	private ref float Cooldown => ref Projectile.localAI[0];
	private ref float Hopped => ref Projectile.localAI[1];
	// Owner only: who this chain has already struck.
	private HashSet<int> visited;
	private int attacks;

	private void Hunt(Player owner) {
		if (++Cooldown < RestTicks)
			return;
		visited = new HashSet<int>();
		NPC target = owner.HasMinionAttackTargetNPC && CanTarget(Main.npc[owner.MinionAttackTargetNPC], owner, Range)
			? Main.npc[owner.MinionAttackTargetNPC]
			: Nearest(owner, Range);
		if (target == null) {
			Cooldown = RestTicks;
			return;
		}
		Cooldown = 0f;
		Hopped = 1f;
		State = Leap;
		Jump(target);
	}

	private void Jump(NPC target) {
		visited.Add(target.whoAmI);
		Aim = target.whoAmI + 1;
		Ticks = Math.Clamp(Vector2.Distance(target.Center, Projectile.Center) / LeapSpeed + 4f, 6f, 30f);
		Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * LeapSpeed;
		Projectile.netUpdate = true;
	}

	private void Rush(Player owner) {
		int index = (int)Aim - 1;
		NPC target = index >= 0 && index < Main.maxNPCs && Main.npc[index].active ? Main.npc[index] : null;
		if (target != null && Ticks > 2f)
			Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * LeapSpeed;
		if (!Main.dedServ)
			Spark();
		if (Main.myPlayer != Projectile.owner || --Ticks > 0f)
			return;
		if (Form >= 3 && target != null)
			Branch(target, owner);
		NPC next = visited != null && Hopped < Hops ? Nearest(owner, HopRange) : null;
		if (next != null) {
			Hopped++;
			Jump(next);
			return;
		}
		if (Form >= 2 && ++attacks % AttacksPerThunder == 0)
			Thunder(target);
		State = Follow;
		Projectile.velocity *= 0.2f;
		Projectile.netUpdate = true;
	}

	private void Thunder(NPC last) {
		if (Form < TopForm || visited == null) {
			Strike(last?.Center ?? Projectile.Center);
			return;
		}
		foreach (int index in visited)
			if (Main.npc[index].active)
				Strike(Main.npc[index].Center);
	}

	private void Strike(Vector2 at) => Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero,
		ModContent.ProjectileType<RaijuStrike>(), Math.Max(1, (int)(Projectile.damage * 1.35f)),
		Projectile.knockBack * 2f, Projectile.owner);

	// A fork from the enemy just hit to the closest other one.
	private void Branch(NPC from, Player owner) {
		NPC to = null;
		float best = BranchRange * BranchRange;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = Vector2.DistanceSquared(npc.Center, from.Center);
			if (npc.whoAmI != from.whoAmI && distance < best && CanTarget(npc, owner, Range)) {
				best = distance;
				to = npc;
			}
		}
		if (to == null)
			return;
		Vector2 span = to.Center - from.Center;
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), from.Center + span / 2f, Vector2.Zero,
			ModContent.ProjectileType<RaijuArc>(), Math.Max(1, Projectile.damage / 2), Projectile.knockBack,
			Projectile.owner, span.X, span.Y, from.whoAmI + 1);
	}

	private NPC Nearest(Player owner, float range) {
		NPC best = null;
		float bestDistance = float.MaxValue;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = Vector2.DistanceSquared(npc.Center, Projectile.Center);
			if (distance < bestDistance && !visited.Contains(npc.whoAmI) && CanTarget(npc, owner, range)) {
				bestDistance = distance;
				best = npc;
			}
		}
		return best;
	}

	private bool CanTarget(NPC npc, Player owner, float range) => npc.CanBeChasedBy(Projectile)
		&& Vector2.DistanceSquared(npc.Center, Projectile.Center) < range * range
		&& Vector2.DistanceSquared(npc.Center, owner.Center) < 900f * 900f
		&& Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (State == Leap && target.whoAmI == (int)Aim - 1)
			Ticks = Math.Min(Ticks, 2f);
	}
}

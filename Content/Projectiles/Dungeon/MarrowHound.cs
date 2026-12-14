using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Dungeon;
using Wispbound.Content.NPCs.Dungeon;

namespace Wispbound.Content.Projectiles.Dungeon;

/// <summary>Skeletal hound minion that leaps at foes and tags them to reassemble as short-lived bone thralls.</summary>
public class MarrowHound : ModProjectile, IMarkSource
{
	private const float SearchRange = 560f;
	private ref float LeapCooldown => ref Projectile.localAI[0];
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 28;
		Projectile.height = 24;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = Projectile.minion = true;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.timeLeft = 2;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	public override bool? CanCutTiles() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			owner.ClearBuff(ModContent.BuffType<MarrowHoundBuff>());
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(ModContent.BuffType<MarrowHoundBuff>()))
			Projectile.timeLeft = 2;

		if (LeapCooldown > 0f)
			LeapCooldown--;

		NPC target = FindTarget(owner);
		if (target != null) {
			Vector2 toTarget = target.Center - Projectile.Center;
			if (LeapCooldown <= 0f && toTarget.Length() < 240f) {
				Projectile.velocity = toTarget.SafeNormalize(Vector2.UnitX) * 13f;
				LeapCooldown = 36f;
				Projectile.netUpdate = true;
			} else if (LeapCooldown < 20f) {
				Vector2 desired = toTarget.SafeNormalize(Vector2.UnitX) * 10f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.12f);
			}
		} else {
			Vector2 home = owner.Center + new Vector2(-owner.direction * (44f + 26f * Projectile.minionPos), -16f);
			Vector2 reach = home - Projectile.Center;
			if (reach.Length() > 1600f)
				Projectile.Center = owner.Center;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, reach.SafeNormalize(Vector2.Zero) * Math.Min(10f, reach.Length() * 0.12f), 0.12f);
		}

		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? -1 : 1;
		Projectile.frame = (int)(Main.GameUpdateCount / 8 % 2);
		Lighting.AddLight(Projectile.Center, 0.25f, 0.15f, 0.45f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		BoneReassembly.Tag(target, Main.player[Projectile.owner], ReassembledBoneAlly.StyleSummon, Projectile.damage);

	private NPC FindTarget(Player owner) {
		NPC marked = Projectile.OwnerMinionAttackTargetNPC;
		if (marked != null && marked.CanBeChasedBy(Projectile) && marked.Distance(owner.Center) < SearchRange * 1.4f)
			return marked;
		NPC best = null;
		float bestDist = SearchRange;
		foreach (NPC npc in Main.ActiveNPCs) {
			float d = npc.Distance(owner.Center);
			if (d < bestDist && npc.CanBeChasedBy(Projectile)) {
				bestDist = d;
				best = npc;
			}
		}
		return best;
	}
}

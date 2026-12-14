using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Hallow;

namespace Wispbound.Content.Projectiles.Hallow;

/// <summary>Firebird fledgling minion that swoops through foes and molts relaunchable feathers.</summary>
public class ZharChick : ModProjectile, IMarkSource
{
	private const float SearchRange = 640f;
	private ref float DashCooldown => ref Projectile.localAI[0];
	private ref float HitsSinceMolt => ref Projectile.localAI[1];
	public Mark Mark => Mark.Shard;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 24;
		Projectile.height = 24;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = Projectile.minion = true;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.timeLeft = 2;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 26;
	}

	public override bool? CanCutTiles() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			owner.ClearBuff(ModContent.BuffType<ZharChickBuff>());
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(ModContent.BuffType<ZharChickBuff>()))
			Projectile.timeLeft = 2;

		if (DashCooldown > 0f)
			DashCooldown--;

		NPC target = FindTarget(owner);
		if (target != null) {
			Vector2 toTarget = target.Center - Projectile.Center;
			if (DashCooldown <= 0f && toTarget.Length() < 280f) {
				Projectile.velocity = toTarget.SafeNormalize(Vector2.UnitX) * 14f;
				DashCooldown = 34f;
				Projectile.netUpdate = true;
			} else if (DashCooldown < 20f) {
				Vector2 desired = toTarget.SafeNormalize(Vector2.UnitX) * 11f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.1f);
			}
		} else {
			float angle = Main.GameUpdateCount * 0.05f + Projectile.minionPos * 1.3f;
			Vector2 home = owner.Center + new Vector2((float)Math.Cos(angle) * 56f, -44f + (float)Math.Sin(angle) * 14f);
			Vector2 reach = home - Projectile.Center;
			if (reach.Length() > 1600f)
				Projectile.Center = owner.Center;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, reach.SafeNormalize(Vector2.Zero) * Math.Min(11f, reach.Length() * 0.12f), 0.12f);
		}

		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? -1 : 1;
		Projectile.frame = (int)(Main.GameUpdateCount / 8 % 2);
		Lighting.AddLight(Projectile.Center, 0.55f, 0.35f, 0.25f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		HitsSinceMolt++;
		if (HitsSinceMolt >= 2f) {
			HitsSinceMolt = 0f;
			FallenFeather.Drop(Projectile, target.Center, FallenFeather.StyleSummon, Projectile.damage, Projectile.knockBack);
		}
	}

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

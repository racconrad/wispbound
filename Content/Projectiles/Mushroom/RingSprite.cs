using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Mushroom;
using Wispbound.Content.NPCs.Mushroom;

namespace Wispbound.Content.Projectiles.Mushroom;

/// <summary>Mushroom-cap fairy minion that orbits enemies, stamps slowing Fairy Rings, and strikes slowed foes.</summary>
public class RingSprite : ModProjectile, IMarkSource
{
	private const float SearchRange = 560f;
	private ref float OrbitTicks => ref Projectile.localAI[0];
	public Mark Mark => Mark.Spore;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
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
			owner.ClearBuff(ModContent.BuffType<RingSpriteBuff>());
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(ModContent.BuffType<RingSpriteBuff>()))
			Projectile.timeLeft = 2;

		NPC target = FindTarget(owner);
		if (target != null) {
			OrbitTicks++;
			if (OrbitTicks >= 95f) {
				OrbitTicks = 0f;
				FairyRingZone.Spawn(Projectile.GetSource_FromThis(), Projectile.owner, target.Center, 78f,
					FairyRingZone.StyleSummon, (int)(Projectile.damage * 0.5f));
			}

			bool slowed = FairyRingSlow.IsSlowed(target);
			Vector2 goal = slowed
				? target.Center
				: target.Center + (Main.GameUpdateCount * 0.11f + Projectile.minionPos * 1.6f).ToRotationVector2() * 68f;
			Vector2 desired = (goal - Projectile.Center).SafeNormalize(Vector2.Zero) * (slowed ? 13f : 10f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.16f);
		} else {
			OrbitTicks = 0f;
			float angle = Main.GameUpdateCount * 0.06f + Projectile.minionPos * 1.4f;
			Vector2 home = owner.Center + new Vector2((float)Math.Cos(angle) * 48f, -38f + (float)Math.Sin(angle) * 12f);
			Vector2 reach = home - Projectile.Center;
			if (reach.Length() > 1600f)
				Projectile.Center = owner.Center;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, reach.SafeNormalize(Vector2.Zero) * Math.Min(10f, reach.Length() * 0.12f), 0.12f);
		}

		Projectile.frame = (int)(Main.GameUpdateCount / 10 % 2);
		Lighting.AddLight(Projectile.Center, 0.2f, 0.45f, 0.8f);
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

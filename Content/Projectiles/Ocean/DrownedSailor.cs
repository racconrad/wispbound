using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Ocean;

namespace Wispbound.Content.Projectiles.Ocean;

public class DrownedSailor : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 22;
		Projectile.height = 30;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	public override bool? CanCutTiles() => false;
	public override bool MinionContactDamage() => true;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead || !owner.HasBuff(ModContent.BuffType<DrownedSailorBuff>())) {
			Projectile.Kill();
			return;
		}
		Projectile.timeLeft = 2;
		bool wetBoost = owner.wet || Projectile.wet || Main.raining;
		Projectile.localNPCHitCooldown = wetBoost ? 22 : 30;
		Projectile.frame = ((int)++Projectile.frameCounter / (wetBoost ? 8 : 12)) % 2;

		NPC target = FindTarget(owner, 520f);
		Vector2 goal = target != null
			? target.Center
			: owner.Center + new Vector2(-owner.direction * (36 + Projectile.minionPos * 20), -18);
		Vector2 toGoal = goal - Projectile.Center;
		float dist = toGoal.Length();
		float speed = (target != null ? 9.5f : 7.5f) * (wetBoost ? 1.25f : 1f);
		if (dist > 14f)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, toGoal / dist * speed, 0.12f);
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
		if (!Main.dedServ && Main.rand.NextBool(12))
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, 0.6f);
	}

	private NPC FindTarget(Player owner, float range) {
		if (owner.HasMinionAttackTargetNPC) {
			NPC t = Main.npc[owner.MinionAttackTargetNPC];
			if (t.CanBeChasedBy(this) && t.DistanceSQ(owner.Center) < range * range)
				return t;
		}
		NPC best = null;
		float bestSq = range * range;
		for (int i = 0; i < Main.maxNPCs; i++) {
			NPC n = Main.npc[i];
			if (!n.CanBeChasedBy(this))
				continue;
			float d = n.DistanceSQ(Projectile.Center);
			if (d < bestSq) {
				bestSq = d;
				best = n;
			}
		}
		return best;
	}
}

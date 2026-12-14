using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Crimson;
using Wispbound.Content.Items.Weapons.Crimson;

namespace Wispbound.Content.Projectiles.Crimson;

public class UpirBatling : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 22;
		Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 26;
	}

	public override bool? CanCutTiles() => false;
	public override bool MinionContactDamage() => true;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead || !owner.HasBuff(ModContent.BuffType<UpirSwarmBuff>())) {
			Projectile.Kill();
			return;
		}
		Projectile.timeLeft = 2;
		bool inDebt = owner.GetModPlayer<UpirDebtPlayer>().BloodDebt > 0;
		Projectile.frame = ((int)++Projectile.frameCounter / (inDebt ? 6 : 9)) % 2;

		NPC target = FindTarget(owner, 520f);
		Vector2 goal = target != null
			? target.Center
			: owner.Center + new Vector2(-owner.direction * (28 + Projectile.minionPos * 18), -36 - (Projectile.minionPos % 2) * 14);
		Vector2 diff = goal - Projectile.Center;
		float dist = diff.Length();
		float speed = (target != null ? 10.5f : 8f) * (inDebt ? 1.2f : 1f);
		if (dist > 12f)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, diff / dist * speed, 0.14f);
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		Main.player[Projectile.owner].GetModPlayer<UpirDebtPlayer>().StealLife(2);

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

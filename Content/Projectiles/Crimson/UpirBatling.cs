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
		if (!Minions.Keep(Projectile, ModContent.BuffType<UpirSwarmBuff>()))
			return;
		bool inDebt = owner.GetModPlayer<UpirDebtPlayer>().BloodDebt > 0;
		Projectile.frame = ((int)++Projectile.frameCounter / (inDebt ? 6 : 9)) % 2;

		NPC target = Minions.Target(Projectile, Projectile.Center, 520f, 520f);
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
}

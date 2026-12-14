using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Jungle;
using Wispbound.Content.NPCs.Jungle;

namespace Wispbound.Content.Projectiles.Jungle;

public class KodamaSprite : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 18;
		Projectile.height = 24;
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
		if (!Minions.Keep(Projectile, ModContent.BuffType<KodamaColonyBuff>()))
			return;
		// Near trees, each Kodama occupies only half a minion slot so the colony doubles.
		if (++Projectile.localAI[0] >= 20f) {
			Projectile.localAI[0] = 0f;
			bool nearTree = JungleStatusNPC.HasNearbyTree(owner.Center, 14);
			Projectile.minionSlots = nearTree ? 0.5f : 1f;
		}
		Projectile.frame = ((int)++Projectile.frameCounter / 12) % 2;

		NPC target = Minions.Target(Projectile, Projectile.Center, 480f, 480f);
		Vector2 goal = target != null
			? target.Center
			: owner.Center + new Vector2(-owner.direction * (32 + Projectile.minionPos * 16), -26 - (Projectile.minionPos % 2) * 14);
		Vector2 toGoal = goal - Projectile.Center;
		float dist = toGoal.Length();
		float speed = target != null ? 10.5f : 8f;
		if (dist > 14f)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, toGoal / dist * speed, 0.12f);
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
	}
}

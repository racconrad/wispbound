using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Snow;

namespace Wispbound.Content.Projectiles.Snow;

// The ghost of a frost fairy: it trails its owner and darts through enemies.
public partial class SpectralFae : ModProjectile, IMarkSource
{
	private const float Range = 600f;
	public Mark Mark => Mark.Haunt;
	public override string Texture => "Wispbound/Content/NPCs/Fae/Seelie/FrostFae";

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 4;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.TrailCacheLength[Type] = 8;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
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

	public override bool MinionContactDamage() => true;
	public override bool? CanCutTiles() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (owner.active && !owner.dead && owner.HasBuff(ModContent.BuffType<SnowMaidenBuff>()))
			Projectile.timeLeft = 2;
		else if (Main.myPlayer == Projectile.owner)
			Projectile.Kill();

		NPC target = FindTarget(owner);
		float phase = Main.GameUpdateCount * 0.05f + Projectile.minionPos * 2.4f;
		// Each fairy aims at its own spot so a group does not fly as one.
		Vector2 goal = target == null
			? owner.Center + new Vector2(-owner.direction * (32f + 22f * Projectile.minionPos), -36f + MathF.Sin(phase) * 6f)
			: target.Center + phase.ToRotationVector2() * 14f;

		Vector2 reach = goal - Projectile.Center;
		if (reach.Length() > 1600f) {
			Projectile.Center = owner.Center;
			Projectile.netUpdate = true;
		}
		float speed = target == null ? Math.Min(9f, reach.Length() * 0.1f) : 11f;
		// Turning slowly carries it past the enemy, so it comes back for another pass.
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, reach.SafeNormalize(Vector2.Zero) * speed,
			target == null ? 0.1f : 0.08f);

		if (++Projectile.frameCounter >= 5) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
		}
		Haunt();
	}

	private NPC FindTarget(Player owner) {
		NPC marked = Projectile.OwnerMinionAttackTargetNPC;
		if (marked != null && marked.CanBeChasedBy(Projectile) && marked.Distance(owner.Center) < Range * 1.5f)
			return marked;

		NPC best = null;
		float range = Range;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(owner.Center);
			if (distance < range && npc.CanBeChasedBy(Projectile)
				&& Collision.CanHitLine(owner.position, owner.width, owner.height, npc.position, npc.width, npc.height)) {
				range = distance;
				best = npc;
			}
		}
		return best;
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Buffs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss;

// A floating gauntlet of the Sovereign. Frames: fist, open hand, pointing hand.
public partial class GauntletMinion : ModProjectile, IMarkSource
{
	private const int Fist = 0;
	private const int Open = 1;
	private const int Point = 2;
	private static readonly Color Light = new(24, 224, 248);

	public Mark Mark => Mark.Void;

	// ai[0] state, ai[1] ticks in it, ai[2] the enemy aimed at, plus one.
	private ref float State => ref Projectile.ai[0];
	private ref float Ticks => ref Projectile.ai[1];
	private ref float Aim => ref Projectile.ai[2];

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 3;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		ProjectileID.Sets.TrailCacheLength[Type] = 8;
		ProjectileID.Sets.TrailingMode[Type] = 2;
	}

	public override void SetDefaults() {
		Projectile.width = 28;
		Projectile.height = 36;
		Projectile.friendly = Projectile.minion = Projectile.netImportant = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 12;
	}

	public override bool? CanCutTiles() => false;
	public override bool MinionContactDamage() => State is Punch or Grip;
	public override bool? CanDamage() => State is Punch or Grip ? null : false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			owner.ClearBuff(ModContent.BuffType<GauntletBuff>());
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(ModContent.BuffType<GauntletBuff>()))
			Projectile.timeLeft = 2;
		// Right hand on the right, left hand on the left, thumbs inward.
		Projectile.spriteDirection = -Side(out _);
		Fight(owner);
		if (Main.dedServ)
			return;
		Lighting.AddLight(Projectile.Center, 0.05f, 0.3f, 0.35f);
		// Light leaking from the broken cuff, at the top of the sprite.
		if (Main.rand.NextBool(State == Punch ? 1 : 6))
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center + new Vector2(0f, -18f).RotatedBy(Projectile.rotation),
				Main.rand.NextVector2Circular(0.6f, 0.6f), Light, 18, -0.02f);
	}

	// Gauntlets take turns: right, left, right, each pair further out.
	private int Side(out int pair) {
		int order = 0;
		foreach (Projectile other in Main.ActiveProjectiles)
			if (other.owner == Projectile.owner && other.ModProjectile is GauntletMinion && other.whoAmI < Projectile.whoAmI)
				order++;
		pair = order / 2;
		return order % 2 == 0 ? 1 : -1;
	}

	private void Hover(Player owner) {
		Projectile.frame = Open;
		Projectile.rotation = owner.velocity.X * 0.02f;
		int side = Side(out int pair);
		Vector2 goal = owner.Center + new Vector2(side * (42f + 34f * pair),
			(float)Math.Sin(Main.GameUpdateCount * 0.07f + pair * 1.6f) * 4f);
		Vector2 offset = goal - Projectile.Center;
		if (offset.LengthSquared() > 1600f * 1600f && Main.myPlayer == Projectile.owner) {
			Projectile.Center = goal;
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = true;
			return;
		}
		// Carries the owner's speed so a running player is not left ahead of them.
		Projectile.velocity = owner.velocity + offset.SafeNormalize(Vector2.Zero) * Math.Min(14f, offset.Length() * 0.18f);
	}
}

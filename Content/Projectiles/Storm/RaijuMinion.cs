using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Storm;

namespace Wispbound.Content.Projectiles.Storm;

public partial class RaijuMinion : ModProjectile, IMarkSource
{
	private const int Follow = 0;
	private const int Leap = 1;
	private const int Frames = 4;

	public Mark Mark => Mark.Static;

	// ai[0] state, ai[1] ticks left in a leap, ai[2] the enemy leapt at, plus one.
	private ref float State => ref Projectile.ai[0];
	private ref float Ticks => ref Projectile.ai[1];
	private ref float Aim => ref Projectile.ai[2];

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = Frames;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		ProjectileID.Sets.TrailCacheLength[Type] = 10;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Projectile.width = 36;
		Projectile.height = 28;
		Projectile.friendly = Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 0f;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override bool? CanCutTiles() => false;
	public override bool? CanDamage() => State == Leap ? null : false;
	public override bool MinionContactDamage() => State == Leap;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		int buff = ModContent.BuffType<RaijuBuff>();
		if (!owner.active || owner.dead) {
			owner.ClearBuff(buff);
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(buff))
			Projectile.timeLeft = 2;
		if (!ReadLevel()) {
			Projectile.Kill();
			return;
		}

		if (State == Follow) {
			Hover(owner);
			if (Main.myPlayer == Projectile.owner)
				Hunt(owner);
		}
		else {
			Rush(owner);
		}
		Animate(owner);
	}

	private void Hover(Player owner) {
		Vector2 goal = owner.Center + new Vector2(-owner.direction * 44f,
			-56f + (float)Math.Sin(Main.GameUpdateCount * 0.08f) * 6f);
		Vector2 offset = goal - Projectile.Center;
		if (offset.LengthSquared() > 1800f * 1800f && Main.myPlayer == Projectile.owner) {
			Projectile.Center = goal;
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = true;
			return;
		}
		Vector2 desired = offset.SafeNormalize(Vector2.Zero) * Math.Min(12f, offset.Length() * 0.15f);
		Projectile.velocity = (Projectile.velocity * 9f + desired) / 10f;
	}

	private void Animate(Player owner) {
		Projectile.spriteDirection = Math.Abs(Projectile.velocity.X) > 0.5f ? Math.Sign(Projectile.velocity.X) : owner.direction;
		Projectile.rotation = State == Follow ? Projectile.velocity.X * 0.03f
			: Projectile.velocity.ToRotation() + (Projectile.spriteDirection < 0 ? MathHelper.Pi : 0f);
		// Two frames floating, two galloping.
		int tick = (int)(Main.GameUpdateCount + Projectile.whoAmI * 7);
		Projectile.frame = State == Follow ? tick / 12 % 2 : 2 + tick / 4 % 2;
		if (!Main.dedServ)
			Lighting.AddLight(Projectile.Center, 0.2f, 0.35f, 0.5f);
	}
}

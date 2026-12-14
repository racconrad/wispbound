using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Forest;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Forest;

public class LanternBearer : ModProjectile, IMarkSource
{
	public const float LightRadius = 72f;
	private bool IsReturning => Projectile.ai[0] == 1;
	public Vector2 LanternCenter => Projectile.Center + new Vector2(Projectile.spriteDirection * 7f, -5f);
	public Mark Mark => Mark.Haunt;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 4;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 18;
		Projectile.height = 28;
		Projectile.minion = true;
		Projectile.netImportant = true;
		Projectile.minionSlots = 1f;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 36;
	}

	public override bool? CanDamage() => IsReturning ? false : null;
	public override bool MinionContactDamage() => true;
	public override bool? CanCutTiles() => false;
	public override bool OnTileCollide(Vector2 oldVelocity) => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead || (Main.myPlayer == Projectile.owner && !owner.HasBuff(ModContent.BuffType<GuideBuff>()))) {
			Projectile.Kill();
			return;
		}
		Projectile.timeLeft = 2;
		Vector2 goal = owner.Bottom + new Vector2(owner.direction * (52f + 20f * Projectile.minionPos), -Projectile.height * 0.5f);
		if (Main.myPlayer == Projectile.owner) UpdateReturnState(owner, goal);
		Projectile.tileCollide = !IsReturning;
		if (IsReturning) {
			Vector2 velocity = (goal - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, velocity, 0.2f);
		}
		else {
			float distance = goal.X - Projectile.Center.X;
			bool grounded = Projectile.velocity.Y == 0f;
			float speed = MathHelper.Clamp(distance * 0.16f, -8f, 8f);
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, speed, 0.24f);
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.38f, 11f);
			if (grounded && Math.Abs(distance) > 8f) {
				float stepSpeed = 1f;
				Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width,
					Projectile.height, ref stepSpeed, ref Projectile.gfxOffY);
				Vector2 step = new(8f * Math.Sign(distance), 0);
				if (goal.Y < Projectile.Center.Y - 20f || Collision.SolidCollision(Projectile.position + step, Projectile.width, Projectile.height))
					Projectile.velocity.Y = -6f;
			}
		}
		UpdateVisuals(owner);
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
		fallThrough = Main.player[Projectile.owner].Bottom.Y > Projectile.Bottom.Y + 20f;
		return true;
	}

	private void UpdateReturnState(Player owner, Vector2 goal) {
		if (Projectile.DistanceSQ(owner.Center) > 1200f * 1200f) {
			Projectile.Center = owner.Center;
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = true;
		}
		if (!IsReturning && Projectile.DistanceSQ(goal) > 300f * 300f) SetReturning(true);
		else if (IsReturning && Projectile.DistanceSQ(goal) < 34f * 34f &&
			!Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height)) SetReturning(false);
	}

	private void SetReturning(bool returning) {
		Projectile.ai[0] = returning ? 1 : 0;
		Projectile.netUpdate = true;
	}

	private void UpdateVisuals(Player owner) {
		if (Main.dedServ) return;
		Projectile.spriteDirection = Math.Abs(Projectile.velocity.X) > 0.5f ? Math.Sign(Projectile.velocity.X) : owner.direction;
		if (!IsReturning && Math.Abs(Projectile.velocity.X) > 0.8f) {
			if (++Projectile.frameCounter >= 7) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 4;
			}
		}
		else Projectile.frame = 0;
		Lighting.AddLight(LanternCenter, 0.34f, 0.5f, 0.34f);
		if (++Projectile.localAI[0] % 9 == 0) {
			float arc = MathHelper.TwoPi * Projectile.localAI[0] / 72f;
			for (int i = 0; i < 3; i++) {
				Vector2 offset = (arc + i * MathHelper.TwoPi / 3f).ToRotationVector2() * LightRadius;
				VfxArt.SpawnDust(LanternCenter + offset, Vector2.Zero, DustID.TintableDustLighted, VfxPalette.For(this), 0.7f);
			}
		}
	}
}

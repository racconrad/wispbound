using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Desert;

namespace Wispbound.Content.Projectiles.Desert;

public partial class ScarabMinion
{
	private const float DetectRange = 640f;
	private const float RamSpeed = 14f;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		int buff = ModContent.BuffType<ScarabBuff>();
		if (!owner.active || owner.dead) {
			owner.ClearBuff(buff);
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(buff))
			Projectile.timeLeft = 2;
		if (Cooldown > 0f)
			Cooldown--;

		NPC target = PickTarget(owner);
		if (Main.myPlayer == Projectile.owner)
			UpdateReturnState(owner, target);

		Projectile.tileCollide = State == Roll;
		if (State == Return)
			FlyToOwner(owner);
		else if (State == Ram)
			UpdateRam();
		else
			UpdateRoll(owner, target);

		UpdateAnimation(owner);
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
		fallThrough = Main.player[Projectile.owner].Bottom.Y > Projectile.Bottom.Y + 24f;
		return true;
	}

	private void UpdateRoll(Player owner, NPC target) {
		Vector2 goal = target != null
			? target.Center
			: owner.Bottom + new Vector2(-owner.direction * (42f + 22f * Projectile.minionPos), -Projectile.height * 0.5f);

		float dx = goal.X - Projectile.Center.X;
		bool grounded = Math.Abs(Projectile.velocity.Y) < 0.2f;
		float desiredX = Math.Abs(dx) > 10f ? MathHelper.Clamp(dx * 0.14f, -6.2f, 6.2f) : 0f;
		Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, desiredX, 0.22f);
		Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.38f, 11f);

		if (grounded && Math.Abs(Projectile.velocity.X) > 0.6f) {
			BallTicks = Math.Min(MaxBallTicks, BallTicks + 1f);
			BallRotation += Projectile.velocity.X * 0.08f / BallScale;
			if (!Main.dedServ && Main.rand.NextBool(7))
				Dust.NewDustPerfect(BallCenter + new Vector2(0f, 6f * BallScale), DustID.Sand, new Vector2(-Projectile.velocity.X * 0.2f, -0.6f), 110, default, 0.8f);
		}

		if (grounded && Math.Abs(dx) > 12f) {
			float stepSpeed = 1f;
			Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width, Projectile.height, ref stepSpeed, ref Projectile.gfxOffY);
			Vector2 ahead = new(10f * Math.Sign(dx), 0f);
			if (goal.Y < Projectile.Center.Y - 24f || Collision.SolidCollision(Projectile.position + ahead, Projectile.width, Projectile.height))
				Projectile.velocity.Y = -6.5f;
		}

		if (target == null || Cooldown > 0f || Main.myPlayer != Projectile.owner)
			return;

		float dist = Vector2.Distance(Projectile.Center, target.Center);
		bool closeEnough = dist <= 200f && (BallTicks >= 45f || dist <= 84f);
		bool airborneTarget = Math.Abs(dx) < 150f && target.Center.Y < Projectile.Center.Y - 40f && BallTicks >= 50f;
		if (closeEnough || airborneTarget) {
			int fallbackDir = Projectile.spriteDirection == 0 ? 1 : Projectile.spriteDirection;
			Vector2 dir = (target.Center - Projectile.Center).SafeNormalize(new Vector2(fallbackDir, 0f));
			State = Ram;
			RamTicks = 22f;
			Projectile.velocity = dir * RamSpeed;
			Projectile.netUpdate = true;
		}
	}

	private void UpdateRam() {
		BallRotation += Projectile.velocity.X * 0.1f / BallScale;
		if (!Main.dedServ && Main.rand.NextBool(2)) {
			Dust dust = Dust.NewDustPerfect(BallCenter, DustID.Sand, -Projectile.velocity * 0.15f, 90, default, 0.9f + BallScale * 0.15f);
			dust.noGravity = true;
		}

		if (Main.myPlayer == Projectile.owner && --RamTicks <= 0f) {
			State = Roll;
			BallTicks *= 0.5f;
			Cooldown = 14f;
			Projectile.velocity *= 0.35f;
			Projectile.netUpdate = true;
		}
	}

	private void UpdateAnimation(Player owner) {
		Projectile.spriteDirection = Math.Abs(Projectile.velocity.X) > 0.4f ? Math.Sign(Projectile.velocity.X) : owner.direction;
		Projectile.rotation = State == Roll ? 0f : Projectile.velocity.X * 0.03f;
		if (State != Roll)
			Projectile.frame = 2;
		else if (Math.Abs(Projectile.velocity.X) > 0.6f && ++Projectile.frameCounter >= 7) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % 2;
		}
		else if (Math.Abs(Projectile.velocity.X) <= 0.6f)
			Projectile.frame = 0;

		if (!Main.dedServ)
			Lighting.AddLight(Projectile.Center, 0.24f, 0.2f, 0.1f);
	}
}

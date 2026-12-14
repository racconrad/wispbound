using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.Projectiles.Abyss;

// Point at the enemy, then punch it; every third time, seize it and squeeze.
public partial class GauntletMinion
{
	private const int Follow = 0;
	private const int Windup = 1;
	private const int Punch = 2;
	private const int Grip = 3;
	private const int RestTicks = 20;
	private const int WindupTicks = 14;
	private const int PunchTicks = 24;
	private const int GripTicks = 36;
	private const int AttacksPerGrip = 3;
	private const float Range = 600f;
	private const float PunchSpeed = 20f;

	// Owner only.
	private int attacks;
	private bool seized;

	// Called once as a grip closes on its enemy, on the owner's client.
	protected virtual void OnSeize(NPC target) { }

	private void Fight(Player owner) {
		bool mine = Main.myPlayer == Projectile.owner;
		int index = (int)Aim - 1;
		NPC target = index >= 0 && index < Main.maxNPCs && Main.npc[index].active ? Main.npc[index] : null;
		Ticks++;

		if (State == Follow || target == null) {
			if (State != Follow) {
				if (mine) Enter(Follow);
				return;
			}
			Hover(owner);
			if (mine && Ticks > RestTicks && Pick(owner) is NPC found) {
				Aim = found.whoAmI + 1;
				Enter(Windup);
			}
			return;
		}

		Vector2 toward = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
		if (State == Windup) {
			Projectile.frame = Point;
			Projectile.velocity = Projectile.velocity * 0.85f - toward * 0.4f;
			Face(toward);
			if (mine && Ticks >= WindupTicks) {
				Enter(++attacks % AttacksPerGrip == 0 ? Grip : Punch);
				Projectile.velocity = toward * PunchSpeed;
			}
		}
		else if (State == Punch) {
			Projectile.frame = Fist;
			Face(Projectile.velocity);
			if (mine && Ticks >= PunchTicks)
				Enter(Follow);
		}
		else {
			Seize(target, toward);
			if (mine && Ticks >= GripTicks)
				Enter(Follow);
		}
	}

	private void Seize(NPC target, Vector2 toward) {
		if (Vector2.DistanceSquared(Projectile.Center, target.Center) > 32f * 32f) {
			// Still reaching: the clock waits.
			Projectile.frame = Open;
			Projectile.velocity = toward * PunchSpeed;
			Face(toward);
			Ticks = System.Math.Min(Ticks, 1f);
			return;
		}
		if (!seized && Main.myPlayer == Projectile.owner) {
			seized = true;
			OnSeize(target);
		}
		Projectile.velocity = Vector2.Zero;
		Projectile.Center = target.Center;
		Projectile.rotation = 0f;
		// The hand opens and closes three times as it crushes.
		Projectile.frame = (int)Ticks / 6 % 2 == 0 ? Open : Fist;
	}

	// The sprite's fingers point down.
	private void Face(Vector2 direction) => Projectile.rotation = direction.ToRotation() - MathHelper.PiOver2;

	private void Enter(int state) {
		State = state;
		Ticks = 0f;
		seized = false;
		Projectile.netUpdate = true;
	}

	private NPC Pick(Player owner) {
		if (owner.HasMinionAttackTargetNPC && CanTarget(Main.npc[owner.MinionAttackTargetNPC], owner))
			return Main.npc[owner.MinionAttackTargetNPC];
		NPC best = null;
		float bestDistance = float.MaxValue;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = Vector2.DistanceSquared(npc.Center, Projectile.Center);
			if (distance < bestDistance && CanTarget(npc, owner)) {
				bestDistance = distance;
				best = npc;
			}
		}
		return best;
	}

	private bool CanTarget(NPC npc, Player owner) => npc.CanBeChasedBy(Projectile)
		&& Vector2.DistanceSquared(npc.Center, owner.Center) < Range * Range
		&& Collision.CanHitLine(owner.Center, 1, 1, npc.Center, 1, 1);

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		if (State == Grip)
			modifiers.SourceDamage *= 0.6f;
	}
}

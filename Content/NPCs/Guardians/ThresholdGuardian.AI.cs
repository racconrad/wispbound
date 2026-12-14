using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Content.NPCs.Guardians;

public partial class ThresholdGuardian
{
	private const int ArrivalTicks = 90, DodgeTicks = 32, DodgeRest = -200, HopTicks = 36;

	private int Phase => NPC.life > NPC.lifeMax * 0.66f ? 1 : NPC.life > NPC.lifeMax * 0.33f ? 2 : 3;

	public override void AI() {
		if (State == Leaving) {
			Leave();
			return;
		}
		if (IsDying) {
			Die();
			return;
		}
		NPC.TargetClosest(false);
		Player target = Main.player[NPC.target];
		if (!target.active || target.dead || NPC.DistanceSQ(target.Center) > 2600f * 2600f) {
			NPC.ai[0] = Leaving;
			NPC.ai[1] = 0f;
			NPC.netUpdate = true;
			return;
		}
		NPC.dontTakeDamage = State == Arriving;
		if (State == Arriving) Arrive();
		else Fight(target);
		if (Math.Abs(NPC.velocity.X) > 0.3f) NPC.direction = NPC.spriteDirection = Math.Sign(NPC.velocity.X);
		if (Phase > Math.Max(1f, NPC.localAI[0])) {
			NPC.localAI[0] = Phase;
			Scream();
			if (Phase > 1) Shed(Phase, false);
		}
		Shine();
	}

	private void Arrive() {
		NPC.velocity = new Vector2(0f, -0.8f);
		if (++NPC.ai[1] == 20f) Scream();
		if (NPC.ai[1] < ArrivalTicks || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.ai[0] = Fighting;
		NPC.ai[1] = 0f;
		NPC.netUpdate = true;
	}

	private void Scream() {
		SoundEngine.PlaySound(SoundID.ForceRoarPitched with { Pitch = 0.55f }, NPC.Center);
		ScreamBurst();
	}

	private void Fight(Player target) {
		// Nothing new starts while any of the last attack is still in the air.
		if (LastCast < 0 || NPC.ai[1] < ReleaseTicks || !AttackAlive()) NPC.ai[1]++;
		if (NPC.ai[3] > DodgeRest) NPC.ai[3]--;
		else if (NPC.DistanceSQ(target.Center) < 130f * 130f) NPC.ai[3] = DodgeTicks;

		bool dodging = NPC.ai[3] > 0f;
		Resize(dodging ? 38 : 72);
		if (dodging) {
			Vector2 away = (NPC.Center - target.Center).SafeNormalize(-Vector2.UnitY);
			NPC.velocity = Vector2.Lerp(NPC.velocity, away * 12f, 0.25f);
			return;
		}

		// Short, quick hops between points around the player rather than a smooth orbit.
		float angle = (int)NPC.ai[1] / HopTicks * 2.4f + NPC.whoAmI;
		Vector2 goal = target.Center + new Vector2(MathF.Cos(angle) * 300f + MathF.Sin(NPC.ai[1] * 0.09f) * 45f, MathF.Sin(angle) * 80f - 180f + MathF.Cos(NPC.ai[1] * 0.13f) * 28f);
		Vector2 pull = (goal - NPC.Center) * 0.2f;
		if (pull.LengthSquared() > 15f * 15f) pull = Vector2.Normalize(pull) * 15f;
		NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.ai[1] >= CastAt - WindupTicks ? Vector2.Zero : pull, 0.3f);
		// She takes on the colour of what she is about to cast, so the element is the warning.
		if (NPC.ai[1] == CastAt - WindupTicks) GuardianFx.Windup(NPC.Center, ElementOf((int)NPC.ai[2]), WindupTicks);
		if (Gather > 0f) GuardianFx.Gather(NPC.Center, ElementOf((int)NPC.ai[2]), Gather, 150f);

		if (NPC.ai[1] < CastAt) return;
		// ai[2] holds the attack she has been winding up, so the pose matches it on every client.
		NPC.ai[1] = 0f;
		NPC.localAI[2] = NPC.ai[2] + 1f;
		Shout();
		aim = NPC.DirectionTo(target.Center);
		for (int side = 0; side < 2; side++)
			GuardianFx.Release(Hand(side), Hand(side).AngleTo(target.Center), ElementOf((int)NPC.ai[2]), 0.8f);
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Cast((int)NPC.ai[2], target);
		NPC.ai[2] = Pick();
		NPC.netUpdate = true;
	}

	private bool AttackAlive() {
		foreach (NPC other in Main.ActiveNPCs)
			if (other.ModNPC is GuardianAttack && (int)other.ai[1] == NPC.whoAmI) return true;
		foreach (Projectile sigil in Main.ActiveProjectiles)
			if (sigil.ModProjectile is ThresholdSigil && (int)sigil.ai[0] == NPC.whoAmI) return true;
		return false;
	}

	private void Resize(int size) {
		if (NPC.width == size) return;
		Vector2 center = NPC.Center;
		NPC.width = NPC.height = size;
		NPC.Center = center;
	}
}

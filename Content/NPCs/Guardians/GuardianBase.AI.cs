using Wispbound.Common.Audio;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Content.NPCs.Guardians;

public abstract partial class GuardianBase
{
	private const int ScreamTicks = 60, BackOffTicks = 70, LeaveTicks = 50;

	public void Enrage(int player) {
		if (Main.netMode == NetmodeID.MultiplayerClient || State != Serene) return;
		NPC.ai[0] = Screaming;
		NPC.ai[1] = NPC.ai[3] = 0f;
		NPC.target = player;
		harmed = true;
		NPC.netUpdate = true;
	}

	public override void AI() {
		if (home == Vector2.Zero) home = NPC.Center;
		// Minions and homing shots must not pick a fight on the player's behalf.
		NPC.chaseable = State != Serene;
		if (State == Serene && (NPC.justHit || NPC.life < NPC.lifeMax) && NPC.lastInteraction < Main.maxPlayers)
			Enrage(NPC.lastInteraction);
		if (State == Serene) Drift();
		else {
			Player target = Main.player[NPC.target];
			if (!target.active || target.dead || NPC.DistanceSQ(target.Center) > 1600f * 1600f) Calm();
			else if (State == Screaming) Scream();
			else Fight(target);
		}
		if (Math.Abs(NPC.velocity.X) > 0.3f) NPC.direction = NPC.spriteDirection = Math.Sign(NPC.velocity.X);
		Shine();
	}

	// The spirit form ignores players: it loops lazily around its home until someone provokes it.
	private void Drift() {
		float t = (float)Main.GameUpdateCount;
		Vector2 goal = home + new Vector2(MathF.Sin(t * 0.011f + NPC.whoAmI) * 160f, MathF.Sin(t * 0.023f) * 48f);
		NPC.velocity = Vector2.Lerp(NPC.velocity, Limit((goal - NPC.Center) * 0.04f, 2.5f), 0.08f);
		if (!Main.dedServ && Main.rand.NextBool(600))
			SoundEngine.PlaySound(SoundID.Pixie with { Pitch = 0.5f, Volume = 0.7f }, NPC.Center);
		if (NPC.ai[3] > 0f) NPC.ai[3]--;
		Purify();
	}

	// A loop around the target with a nervous wobble, like a pixie that will not leave you alone.
	protected Vector2 Pester(Player target, float radius = 90f) {
		float t = (float)Main.GameUpdateCount * 0.045f + NPC.whoAmI * 2f;
		float wobble = 1f + 0.25f * MathF.Sin(t * 3.1f);
		return target.Center + new Vector2(MathF.Cos(t) * radius * wobble, MathF.Sin(t * 1.3f) * radius * 0.6f - 30f);
	}

	// How each true form moves between casts; overridden so every guardian fights with its own rhythm.
	protected virtual Vector2 Stalk(Player target, float t) => Pester(target, 110f);
	protected virtual float FightSpeed => 6f;

	private void Scream() {
		NPC.velocity *= 0.9f;
		if (++NPC.ai[1] == 1f) {
			SoundEngine.PlaySound(SoundID.ForceRoarPitched with { Pitch = 0.8f }, NPC.Center);
			ScreamBurst();
		}
		if (!Main.dedServ && NPC.ai[1] < 50f) {
			// the core cracks open: element light spirals out of it before the true form shows
			float a = NPC.ai[1] * 0.6f;
			for (int i = 0; i < 2; i++) {
				Vector2 dir = (a + i * MathHelper.Pi).ToRotationVector2();
				new RoundGlowParticle(NPC.Center + dir * 6f, dir.RotatedBy(0.8f) * 4f, i == 0 ? Element.Light : Element.Mid, 0.8f, 22).Emit();
			}
		}
		if (NPC.ai[1] == 50f && !Main.dedServ) ScreamBurst();
		if (NPC.ai[1] < ScreamTicks || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.ai[0] = Fighting;
		NPC.ai[1] = 0f;
		NPC.netUpdate = true;
	}

	private void Calm() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.ai[0] = Serene;
		NPC.ai[1] = NPC.ai[2] = NPC.ai[3] = 0f;
		NPC.life = NPC.lifeMax;
		NPC.lastInteraction = 255;
		home = NPC.Center;
		NPC.netUpdate = true;
	}

	// She pesters the player as a small fairy, backs off to cast, then flits away before coming back.
	private void Fight(Player target) {
		bool desperate = NPC.life < NPC.lifeMax * 0.4f;
		int cadence = desperate ? 170 : 220;
		float t = ++NPC.ai[1];
		Vector2 away = (NPC.Center - target.Center).SafeNormalize(-Vector2.UnitY);
		Vector2 goal = t < 0f ? target.Center + away * 420f
			: t > cadence - BackOffTicks ? target.Center + away * 320f : Stalk(target, t);
		NPC.velocity = Vector2.Lerp(NPC.velocity, Limit((goal - NPC.Center) * 0.07f, FightSpeed), 0.1f);

		Foretell(cadence - (int)t);
		if (t < cadence) return;
		NPC.ai[1] = -LeaveTicks;
		BossAudio.Play(BossAudio.FaeCast, NPC.Center);
		aim = NPC.DirectionTo(target.Center);
		recoilLeft = RecoilTicks;
		GuardianFx.Release(NPC.Center, aim.ToRotation(), Element);
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		// Every third cast below 40% life is the desperate one.
		int cast = (int)NPC.ai[2]++;
		Cast(desperate && cast % 3 == 0 ? 3 : Main.rand.Next(3), target);
		NPC.netUpdate = true;
	}

	private static Vector2 Limit(Vector2 v, float max) => v.LengthSquared() > max * max ? Vector2.Normalize(v) * max : v;

	protected int Spawn(AttackKind kind, Vector2 position, Vector2 velocity, int variant = 0) =>
		GuardianAttack.Spawn(NPC, kind, position, velocity, variant: variant);

	protected void Serpent(AttackKind kind, Vector2 position, Vector2 velocity, int segments) =>
		GuardianAttack.Serpent(NPC, kind, position, velocity, segments);
}

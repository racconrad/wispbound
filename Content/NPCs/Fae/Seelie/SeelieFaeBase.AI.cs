using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Fae.Seelie;

public abstract partial class SeelieFaeBase
{
	private const float StateIdle = 0f;
	private const float StateLead = 1f;
	private const float StateWander = 2f;
	private const float BuffRadiusSq = 192f * 192f;
	private const float NoticeRadiusSq = 224f * 224f;

	public override void AI() {
		GrantProximityBuff();
		EmitLightAndAmbient();

		if (Spec.IsKodama)
			TickKodamaRattle();

		if (NPC.ai[0] == StateLead)
			RunLeadAI();
		else
			RunIdleOrWanderAI();

		if (MathF.Abs(NPC.velocity.X) > 0.15f)
			NPC.direction = NPC.velocity.X > 0f ? 1 : -1;
		NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.05f, -0.25f, 0.25f);
	}

	private void GrantProximityBuff() {
		int buff = BuffType;
		foreach (Player p in Main.ActivePlayers) {
			if (!p.dead && Vector2.DistanceSquared(p.Center, NPC.Center) <= BuffRadiusSq)
				p.AddBuff(buff, 90);
		}
	}

	private void EmitLightAndAmbient() {
		Lighting.AddLight(NPC.Center, Spec.GlowColor.ToVector3() * (Spec.IsKodama ? 0.35f : 0.6f));
		if (Main.netMode == NetmodeID.Server || !Main.rand.NextBool(NPC.ai[0] == StateLead ? 3 : 16))
			return;
		Vector2 vel = NPC.ai[0] == StateLead ? -NPC.velocity * 0.15f : new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -0.35f);
		Dust d = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(8f, 8f), DustID.TintableDustLighted, vel, 80, Spec.GlowColor, 0.85f);
		d.noGravity = true;
	}

	private void TickKodamaRattle() {
		if (NPC.localAI[1] > 0f) { NPC.localAI[1]--; return; }
		if (++NPC.localAI[2] < 180f) return;
		NPC.localAI[2] = 0f;
		NPC.localAI[1] = 32f;
		if (Main.netMode != NetmodeID.Server)
			SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.2f, Pitch = 0.7f }, NPC.Center);
	}

	private void RunIdleOrWanderAI() {
		NPC.noTileCollide = false;
		NPC.localAI[0] += 0.05f;
		Vector2 desired = new(MathF.Cos(NPC.localAI[0] * 0.6f) * 1.15f, MathF.Sin(NPC.localAI[0]) * 0.85f);

		Player near = FindNearestPlayer(out float distSq);
		if (near != null && distSq <= NoticeRadiusSq) {
			Vector2 offset = new(near.Center.X + MathF.Cos(NPC.localAI[0] * 0.5f) * 64f, near.Center.Y - 48f + MathF.Sin(NPC.localAI[0]) * 18f);
			desired = (offset - NPC.Center).SafeNormalize(Vector2.Zero) * 1.8f;
			if (NPC.ai[0] == StateIdle && ++NPC.ai[1] >= 180f && Main.netMode != NetmodeID.MultiplayerClient)
				TryBeginLead();
		}
		else if (NPC.ai[0] == StateWander && ++NPC.ai[1] >= 600f) {
			NPC.ai[0] = StateIdle;
			NPC.ai[1] = 0f;
		}

		NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.08f);
		if (NPC.collideX) NPC.velocity.X = -NPC.velocity.X * 0.6f;
		if (NPC.collideY) NPC.velocity.Y = -NPC.velocity.Y * 0.6f;
	}

	private void TryBeginLead() {
		bool found = SeelieGrottoLocator.TryFindNearestGrotto(NPC.Center.ToTileCoordinates(), 300, out Point grotto);
		NPC.ai[0] = found ? StateLead : StateWander;
		NPC.ai[1] = 0f;
		if (found) { NPC.ai[2] = grotto.X * 16 + 8; NPC.ai[3] = grotto.Y * 16 + 8; }
		NPC.netUpdate = true;
	}

	private void RunLeadAI() {
		NPC.noTileCollide = true;
		NPC.localAI[0] += 0.08f;
		Vector2 goal = new(NPC.ai[2], NPC.ai[3]);
		Vector2 toGoal = goal - NPC.Center;
		float goalDist = toGoal.Length();

		if (goalDist <= 64f) {
			Vector2 orbit = goal + new Vector2(MathF.Cos(NPC.localAI[0] * 1.5f) * 28f, MathF.Sin(NPC.localAI[0] * 1.5f) * 16f - 20f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, (orbit - NPC.Center) * 0.1f, 0.12f);
			if (++NPC.ai[1] >= 240f) {
				if (NPC.localAI[3] == 0f) {
					NPC.localAI[3] = 1f;
					SpawnFinishBurst();
				}
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					NPC.active = false;
					if (Main.netMode == NetmodeID.Server)
						NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
				}
			}
			return;
		}

		Player near = FindNearestPlayer(out float pDistSq);
		if (near == null || pDistSq > 240f * 240f) {
			NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(MathF.Cos(NPC.localAI[0]) * 1.2f, MathF.Sin(NPC.localAI[0] * 1.4f)), 0.08f);
			return;
		}

		Vector2 dir = toGoal / goalDist;
		Vector2 desired = dir * 3.2f + new Vector2(-dir.Y, dir.X) * MathF.Sin(NPC.localAI[0] * 1.6f) * 0.9f;
		NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.09f);
	}

	private void SpawnFinishBurst() {
		if (Main.netMode == NetmodeID.Server) return;
		for (int i = 0; i < 14; i++) {
			Dust d = Dust.NewDustPerfect(NPC.Center, DustID.TintableDustLighted, Main.rand.NextVector2Circular(2.4f, 2.4f), 60, Spec.GlowColor, 1.15f);
			d.noGravity = true;
		}
		SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.4f, Pitch = 0.4f }, NPC.Center);
	}

	private Player FindNearestPlayer(out float bestDistSq) {
		Player best = null;
		bestDistSq = float.MaxValue;
		foreach (Player p in Main.ActivePlayers) {
			if (p.dead) continue;
			float dSq = Vector2.DistanceSquared(p.Center, NPC.Center);
			if (dSq < bestDistSq) { bestDistSq = dSq; best = p; }
		}
		return best;
	}
}

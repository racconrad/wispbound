using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Abyss;

public partial class SovereignGauntlet
{
	private const float SwatReach = 150f;

	private void Slam(HollowSovereign master, Player player, int t, int ticks) {
		float u = t / (float)ticks;
		int lockAt = SovereignRules.LockTick(Move.Slam, ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Slam, ticks);
		int diveAt = hitAt - (int)(ticks * 0.06f);
		bool recover = t >= (int)(ticks * 0.72f);
		Vector2 mark = master.MarkHand;
		float floor = SovereignWorld.FloorY(mark);
		SetPose(recover ? Pose.Grab : t >= hitAt ? Pose.Open : t >= diveAt ? Pose.Fist : Pose.Claw);
		if (t < lockAt) {
			goal = player.Center + new Vector2(0f, u < 0.2f ? -250f : -340f);
			follow = 0.045f;
			smooth = 0.1f;
			Face(MathHelper.PiOver2, 0.08f);
			return;
		}
		Face(MathHelper.PiOver2, 0.2f);
		if (t < diveAt) {
			// The hand rises a little and trembles: the floor below it is marked.
			goal = new Vector2(mark.X, floor - 380f) + Main.rand.NextVector2Circular(2.5f, 2.5f);
			follow = 0.1f;
			smooth = 0.14f;
			SovereignFx.Marker(new Vector2(mark.X, floor), (t - lockAt) / (float)(diveAt - lockAt));
		}
		else if (!recover) {
			goal = new Vector2(mark.X, floor - 36f);
			follow = t < hitAt ? 0.4f : 0.2f;
			smooth = t < hitAt ? 0.34f : 0.3f;
			strike = t < hitAt + 8;
			if (t == diveAt)
				BossAudio.Play(BossAudio.SovereignSwing, NPC.Center);
			if (t < hitAt)
				SovereignFx.Streak(NPC.Center, Vector2.UnitY * 30f);
			if (t == hitAt) {
				master.Recoil(new Vector2(0f, -6f));
				SovereignShade.Pulse(NPC.Center, ArtPath, State, drawRot);
				SovereignFx.Impact(new Vector2(mark.X, floor), 1f);
				SovereignAttacks.Fissures(master.NPC, new Vector2(mark.X, floor), 2 + master.Stage);
				SovereignAttacks.Rubble(master.NPC, new Vector2(mark.X, floor), 4 + 2 * master.Stage);
			}
		}
		else {
			goal = Rest(master);
			follow = 0.045f;
			smooth = 0.1f;
		}
	}

	private void Swat(HollowSovereign master, Player player, int t, int ticks) {
		float u = t / (float)ticks;
		int lockAt = SovereignRules.LockTick(Move.Swat, ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Swat, ticks);
		int side = master.Side(Move.Swat);
		Vector2 mark = master.MarkHand;
		SetPose(u < 0.1f || t >= hitAt + 16 ? Pose.Fist : t < lockAt ? Pose.Claw : t < hitAt ? Pose.Palm : Pose.Open);
		if (u < 0.1f) {
			goal = Rest(master);
			follow = 0.06f;
			return;
		}
		if (u < 0.5f) {
			// Following you like a hand reaching out, lazily.
			goal = player.Center + new Vector2(-side * 240f, -30f + 20f * MathF.Sin(t * 0.07f));
			follow = 0.05f + 0.015f * master.Stage;
			smooth = 0.1f;
			Face((player.Center - NPC.Center).ToRotation(), 0.06f);
		}
		else if (t < lockAt) {
			goal = player.Center + new Vector2(-side * 380f, -40f) + Main.rand.NextVector2Circular(3f, 3f);
			follow = 0.1f;
			smooth = 0.16f;
			Face(side > 0 ? 0f : MathHelper.Pi, 0.12f);
		}
		else if (t < hitAt) {
			goal = mark + new Vector2(side * 300f, 0f);
			follow = 0.22f;
			smooth = 0.28f;
			strike = true;
			Face(side > 0 ? 0f : MathHelper.Pi, 0.3f);
			SovereignFx.Streak(NPC.Center, new Vector2(side * 30f, 0f));
			if (t == lockAt)
				BossAudio.Play(BossAudio.SovereignSwing, NPC.Center);
		}
		else {
			goal = t < hitAt + 16 ? mark + new Vector2(side * 330f, 0f) : Rest(master);
			follow = 0.07f;
			smooth = 0.12f;
			strike = t < hitAt + 6;
			if (t == hitAt) {
				master.Recoil(new Vector2(side * 4f, 0f));
				SovereignShade.Pulse(NPC.Center, ArtPath, State, drawRot);
				SovereignFx.Impact(NPC.Center, 0.6f);
				SovereignAttacks.Fissure(master.NPC, new Vector2(NPC.Center.X + side * SwatReach, NPC.Center.Y), 40);
			}
		}
	}
}

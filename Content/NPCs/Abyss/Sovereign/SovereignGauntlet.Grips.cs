using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Abyss;

public partial class SovereignGauntlet
{
	// A claw that closes on the spot: a small crush at once and a heavy one right after.
	private void Grab(HollowSovereign master, Player player, int t, int ticks) {
		float u = t / (float)ticks;
		int lockAt = SovereignRules.LockTick(Move.Grab, ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Grab, ticks);
		int crushAt = hitAt + 26;
		Vector2 mark = master.MarkHand;
		float floor = SovereignWorld.FloorY(mark);
		SetPose(t < hitAt ? Pose.Claw : u < 0.78f ? Pose.Grab : Pose.Fist);
		if (t < lockAt) {
			goal = player.Center + new Vector2(master.Side(Move.Grab) * 200f, -180f + 18f * MathF.Sin(t * 0.09f));
			follow = 0.05f;
			smooth = 0.1f;
			Face((player.Center - NPC.Center).ToRotation(), 0.06f);
			return;
		}
		if (t < hitAt) {
			goal = mark + new Vector2(0f, -40f);
			follow = 0.14f;
			smooth = 0.2f;
			Face(MathHelper.PiOver2, 0.14f);
			SovereignFx.Marker(new Vector2(mark.X, floor), (t - lockAt) / (float)(hitAt - lockAt));
			return;
		}
		goal = new Vector2(mark.X, Math.Min(mark.Y, floor - 40f));
		follow = 0.2f;
		smooth = 0.3f;
		strike = t < hitAt + 6 || t >= crushAt - 4 && t < crushAt + 8;
		if (t == hitAt) {
			master.Recoil(new Vector2(0f, -3f));
			SovereignFx.Impact(goal, 0.5f);
		}
		else if (t == crushAt) {
			master.Recoil(new Vector2(0f, -7f));
			SovereignShade.Pulse(NPC.Center, ArtPath, State, drawRot);
			SovereignFx.Impact(new Vector2(mark.X, floor), 1.1f);
			SovereignAttacks.Fissures(master.NPC, new Vector2(mark.X, floor), 2 + master.Stage);
			SovereignAttacks.Rubble(master.NPC, new Vector2(mark.X, floor), 5 + master.Stage);
		}
		else if (u > 0.78f) {
			goal = Rest(master);
			follow = 0.045f;
			smooth = 0.1f;
		}
	}

	// The finger takes aim, the hand draws back, and two thin beams leave the fingertip.
	private void PointShot(HollowSovereign master, Player player, int t, int ticks) {
		float u = t / (float)ticks;
		int lockAt = SovereignRules.LockTick(Move.Point, ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Point, ticks);
		int side = master.Side(Move.Point);
		SetPose(u < 0.08f ? Pose.Fist : Pose.Point);
		Vector2 aimAt = t < lockAt ? player.Center : master.MarkHand;
		float aim = (aimAt - NPC.Center).ToRotation();
		Vector2 direction = aim.ToRotationVector2();
		Vector2 tip = NPC.Center + direction * 52f;
		if (u < 0.08f) {
			goal = Rest(master);
			follow = 0.06f;
			return;
		}
		if (t < lockAt) {
			goal = player.Center + new Vector2(side * 340f, -130f + 14f * MathF.Sin(t * 0.07f));
			follow = 0.05f;
			smooth = 0.1f;
			Face(aim, 0.1f);
		}
		else if (t < hitAt) {
			goal = NPC.Center - direction * 26f;
			follow = 0.08f;
			smooth = 0.14f;
			Face(aim, 0.3f);
		}
		else {
			goal = t < hitAt + 30 ? NPC.Center : Rest(master);
			follow = 0.05f;
			smooth = 0.1f;
		}
		if (t > 6 && t < hitAt && t % 2 == 0)
			SovereignFx.Gather(tip, 20f + (hitAt - t) * 0.6f, SovereignFx.Pale);
		// The beams show their guide for 18 ticks before they fire, so they are launched ahead of the moment the hand recoils.
		int first = hitAt - 18, second = hitAt + 2;
		if (t == hitAt || t == second + 18) {
			master.Recoil(-aim.ToRotationVector2() * 3f);
			pop = 0.1f;
		}
		if (t != first && t != second)
			return;
		SovereignAttacks.Beam(master.NPC, NPC, tip, t == first ? aim : (player.Center - tip).ToRotation(), 0f);
	}

	// The claw digs into the floor on one side and drags across the arena, leaving cracks that erupt behind it.
	private void Rake(HollowSovereign master, Player player, int t, int ticks) {
		float u = t / (float)ticks;
		int lockAt = SovereignRules.LockTick(Move.Rake, ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Rake, ticks);
		int side = master.Side(Move.Rake);
		Vector2 mark = master.MarkHand;
		float floor = SovereignWorld.FloorY(mark);
		float startX = mark.X - side * 460f;
		float endX = mark.X + side * 460f;
		float heading = side > 0 ? 0f : MathHelper.Pi;
		SetPose(u < 0.1f || t >= hitAt + 46 ? Pose.Fist : Pose.Claw);
		if (t < lockAt) {
			goal = player.Center + new Vector2(-side * 380f, -90f);
			follow = 0.05f;
			smooth = 0.1f;
			Face(heading, 0.06f);
		}
		else if (t < hitAt) {
			goal = new Vector2(startX, floor - 70f);
			follow = 0.14f;
			smooth = 0.2f;
			Face(heading, 0.14f);
			SovereignFx.Marker(new Vector2(startX, floor), (t - lockAt) / (float)(hitAt - lockAt));
		}
		else if (t < hitAt + 46) {
			goal = new Vector2(endX, floor - 44f);
			follow = 0.08f;
			smooth = 0.26f;
			strike = true;
			Face(heading, 0.3f);
			if (t == hitAt) {
				master.Recoil(new Vector2(0f, -4f));
				SovereignFx.Impact(new Vector2(NPC.Center.X, floor), 0.5f);
				BossAudio.Play(BossAudio.SovereignSwing, NPC.Center);
			}
			SovereignFx.Scrape(new Vector2(NPC.Center.X, floor), side);
			if ((t - hitAt) % 12 == 0)
				SovereignAttacks.Fissure(master.NPC, new Vector2(NPC.Center.X, floor), 40);
		}
		else {
			goal = Rest(master);
			follow = 0.045f;
			smooth = 0.1f;
		}
	}
}

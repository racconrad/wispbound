using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// The sword: its blows are magic cuts of light. It turns to throw crescents, drives into the floor, or sweeps the arena.
public class SovereignSword : SovereignPiece
{
	internal override PieceKind Kind => PieceKind.Sword;
	protected override int BaseLife => 1350;
	protected override Point Size => new(48, 140);
	protected override Vector2 Anchor => new(138f, 30f);
	protected override int GoreType => ModContent.GoreType<SovereignSwordGore>();
	protected override Vector2 FormFrom => new(80f, -460f);
	protected override float FormSpin => 0.6f;

	protected override void Perform(HollowSovereign master, Player player) {
		Step step = master.CurrentStep;
		int t = master.StepTimer;
		if (player == null || step.Sword == Move.Rest) {
			Idle(master, 0.07f);
			return;
		}
		switch (step.Sword) {
			case Move.Volley: Volley(master, player, t, step.Ticks); break;
			case Move.Sweep: Sweep(master, player, t, step.Ticks); break;
			default: Stab(master, player, t, step); break;
		}
	}

	// The art points blade-down, so a rotation of zero is a downward stab.
	private void Aim(float angle, float amount) => drawRot = Utils.AngleLerp(drawRot, angle - MathHelper.PiOver2, amount);

	private static float Ease(float t) => t * t * (3f - 2f * t);

	// While the sword turns on itself it leaves a swirl of crescents behind its tip.
	private void SpinTrail() {
		if (Tick % 3 == 0)
			SovereignFx.Slash(NPC.Center, drawRot + MathHelper.PiOver2 - 0.9f, 76f, 0.7f, 12, 9f);
	}

	private void Volley(HollowSovereign master, Player player, int t, int ticks) {
		float u = t / (float)ticks;
		int side = master.Side(Move.Volley);
		goal = player.Center + new Vector2(side * 340f, -150f + 18f * MathF.Sin(t * 0.06f));
		follow = 0.07f;
		smooth = 0.12f;
		if (u < 0.2f) {
			drawRot = MathHelper.TwoPi * Ease(u / 0.2f);
			SpinTrail();
			return;
		}
		float aim = (player.Center - NPC.Center).ToRotation();
		Aim(aim, 0.08f);
		Vector2 tip = NPC.Center + aim.ToRotationVector2() * 76f;
		for (int shot = 0; shot < SovereignRules.VolleyShots; shot++) {
			int at = SovereignRules.VolleyTick(ticks, shot);
			if (t >= at - 24 && t < at && t % 2 == 0)
				SovereignFx.Gather(tip, 24f + (at - t), SovereignFx.Pale);
			if (t != at)
				continue;
			pop = 0.1f;
			master.Recoil(-aim.ToRotationVector2() * 2.5f);
			if (!Main.dedServ) {
				BossAudio.Play(BossAudio.SovereignShot, tip);
				SovereignFx.Slash(tip - aim.ToRotationVector2() * 30f, aim, 30f, 1.1f, 16, 14f);
			}
			SovereignAttacks.Slashes(master.NPC, tip, player.Center, 3 + master.Stage, 0.55f, 5.5f + 0.5f * master.Stage);
		}
	}

	private void Stab(HollowSovereign master, Player player, int t, Step step) {
		int ticks = step.Ticks;
		float u = t / (float)ticks;
		int lockAt = SovereignRules.LockTick(Move.Stab, ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Stab, ticks);
		int diveAt = hitAt - (int)(ticks * 0.08f);
		float offset = step.Hand != Move.Rest ? master.Side(Move.Stab) * 280f : 0f;
		Vector2 mark = master.MarkSword;
		float floor = SovereignWorld.FloorY(mark);
		float x = mark.X + offset;
		if (t < lockAt) {
			goal = player.Center + new Vector2(offset, -380f);
			follow = 0.06f;
			smooth = 0.12f;
			if (u < 0.22f) {
				drawRot = MathHelper.TwoPi * Ease(u / 0.22f);
				SpinTrail();
			}
			else {
				drawRot = Utils.AngleLerp(drawRot, 0f, 0.1f);
			}
		}
		else if (t < diveAt) {
			goal = new Vector2(x, floor - 400f) + Main.rand.NextVector2Circular(2.5f, 2.5f);
			follow = 0.12f;
			smooth = 0.16f;
			drawRot = Utils.AngleLerp(drawRot, 0f, 0.2f);
			SovereignFx.Marker(new Vector2(x, floor), (t - lockAt) / (float)(diveAt - lockAt));
		}
		else if (t < (int)(ticks * 0.74f)) {
			goal = new Vector2(x, floor - 72f);
			follow = t < hitAt ? 0.35f : 0.2f;
			smooth = 0.3f;
			strike = t < hitAt + 8;
			if (t == diveAt)
				BossAudio.Play(BossAudio.SovereignSwing, NPC.Center);
			// The plunge is a column of cuts falling with the blade.
			if (t < hitAt && t % 2 == 0)
				SovereignFx.Slash(NPC.Center + new Vector2(0f, -80f), MathHelper.PiOver2, 80f, 0.5f, 10, 10f);
			if (t == hitAt) {
				master.Recoil(new Vector2(0f, -5f));
				BossAudio.Play(BossAudio.SovereignStab, NPC.Bottom);
				SovereignShade.Pulse(NPC.Center, ArtPath, State, drawRot);
				SovereignFx.Impact(new Vector2(x, floor), 0.9f);
				SovereignAttacks.Fissures(master.NPC, new Vector2(x, floor), 1 + master.Stage);
			}
		}
		else {
			goal = t < (int)(ticks * 0.82f) ? new Vector2(x, floor - 300f) : Rest(master);
			follow = 0.06f;
			smooth = 0.12f;
		}
	}

	// The sword leans back beside you, then crosses the arena at your height in one cut and throws crescents ahead of it.
	private void Sweep(HollowSovereign master, Player player, int t, int ticks) {
		int lockAt = SovereignRules.LockTick(Move.Sweep, ticks);
		int hitAt = SovereignRules.ImpactTick(Move.Sweep, ticks);
		int side = master.Side(Move.Sweep);
		Vector2 mark = master.MarkSword;
		float heading = side > 0 ? MathHelper.Pi : 0f;
		if (t < lockAt) {
			goal = player.Center + new Vector2(side * 430f, -40f + 20f * MathF.Sin(t * 0.08f));
			follow = 0.06f;
			smooth = 0.12f;
			drawRot = Utils.AngleLerp(drawRot, side * 0.9f, 0.07f);
		}
		else if (t < hitAt) {
			goal = mark + new Vector2(side * 520f, 0f);
			follow = 0.1f;
			smooth = 0.16f;
			drawRot = Utils.AngleLerp(drawRot, side * 1.2f, 0.1f);
			if (t % 4 == 0)
				SovereignFx.Slash(NPC.Center - new Vector2(side * 40f, 0f), -heading, 70f, 0.8f, 14, 8f);
		}
		else if (t < hitAt + 30) {
			goal = mark + new Vector2(-side * 520f, 0f);
			follow = 0.17f;
			smooth = 0.3f;
			strike = true;
			drawRot = Utils.AngleLerp(drawRot, -side * 0.9f, 0.18f);
			if (t % 2 == 0)
				SovereignFx.Slash(NPC.Center - heading.ToRotationVector2() * 90f, heading, 130f, 1f, 14, 16f);
			if (t == hitAt) {
				BossAudio.Play(BossAudio.SovereignSwing, NPC.Center);
				SovereignAttacks.Slashes(master.NPC, NPC.Center, NPC.Center + heading.ToRotationVector2() * 100f, 3, 0.35f, 6.5f, 1.5f);
			}
		}
		else {
			goal = Rest(master);
			follow = 0.05f;
			smooth = 0.1f;
			if (t == hitAt + 30)
				master.Recoil(new Vector2(-side * 3f, 0f));
		}
	}
}

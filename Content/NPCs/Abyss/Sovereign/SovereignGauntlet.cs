using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs.Abyss;

// The hand: slams the floor, chases with a claw, grabs, points a beam and rakes the floor.
// Six poses, never redrawn in code, and a pose change is a pop of the whole hand, never a flip.
public partial class SovereignGauntlet : SovereignPiece
{
	private enum Pose { Fist, Open, Point, Grab, Claw, Palm }

	// Direction the fingers point in the art, in screen radians: every pose hangs from its cuff, the pointing finger straight down.
	private float Forward => pose == Pose.Point ? MathHelper.PiOver2 : 1.85f;

	private Pose pose = Pose.Fist;
	private int poseChangedAt = -100;

	internal override PieceKind Kind => PieceKind.Gauntlet;
	protected override int BaseLife => 1350;
	protected override Point Size => new(64, 64);
	protected override Vector2 Anchor => new(-108f, 66f);
	protected override int GoreType => ModContent.GoreType<SovereignGauntletGore>();
	protected override Vector2 FormFrom => new(-260f, 320f);
	protected override float FormSpin => -0.7f;
	protected override bool Shadowed => true;
	protected override string ArtPath => Texture + (pose == Pose.Fist ? "" : pose.ToString());

	// The pop and its dust only fire when the pose really changes, and never twice within half a second.
	private void SetPose(Pose next) {
		if (next == pose)
			return;
		pose = next;
		if (Tick - poseChangedAt < 30)
			return;
		poseChangedAt = Tick;
		pop = 0.16f;
		SovereignSignature.Burst(Kind, NPC.Center, 0.4f);
	}

	private void Face(float angle, float amount = 0.1f) => drawRot = Utils.AngleLerp(drawRot, angle - Forward, amount);

	protected override void Perform(HollowSovereign master, Player player) {
		Step step = master.CurrentStep;
		int t = master.StepTimer;
		if (player == null || step.Hand == Move.Rest) {
			SetPose(Tick % 240 < 24 ? Pose.Claw : Pose.Fist);
			Idle(master, 0.07f);
			Face(master.Tilt + Forward, 0.08f);
			return;
		}
		switch (step.Hand) {
			case Move.Slam: Slam(master, player, t, step.Ticks); break;
			case Move.Swat: Swat(master, player, t, step.Ticks); break;
			case Move.Point: PointShot(master, player, t, step.Ticks); break;
			case Move.Rake: Rake(master, player, t, step.Ticks); break;
			default: Grab(master, player, t, step.Ticks); break;
		}
	}
}

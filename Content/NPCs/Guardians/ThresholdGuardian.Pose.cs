using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.NPCs.Guardians;

// Her sheet: 3 phases x 10 frames; per phase 0-3 hover, then wind-up and release frames for
// hands raised (4-5), arms spread (6-7) and hands joined in front (8-9). Every attack leaves from her hands.
public partial class ThresholdGuardian
{
	private const int FramesPerPhase = 10, WindupTicks = 75, ReleaseTicks = 26;

	private enum Pose { Raised, Spread, Joined }

	// The direction of her last cast, for the recoil.
	private Vector2 aim = Vector2.UnitX;

	// Ticks from the moment the last attack is gone to the next cast: a pause, then the spinning charge.
	private int CastAt => 190 - Phase * 10;

	// localAI[2]: the attack last cast, plus one; zero before the first cast.
	private int LastCast => (int)NPC.localAI[2] - 1;

	private static Pose PoseOf(int attack) => attack switch {
		Feathers or Dawn or Motes => Pose.Raised,
		Orbs or Embers or Fan => Pose.Joined,
		_ => Pose.Spread
	};

	// Hand offsets from the centre of the 100 x 102 sheet cell (left hand; the right one mirrors it), measured on the art.
	private Vector2 Hand(int side) {
		Vector2 at = PoseOf(LastCast < 0 ? (int)NPC.ai[2] : LastCast) switch {
			Pose.Raised => new Vector2(-24f, -28f),
			Pose.Spread => new Vector2(-42f, 4f),
			_ => new Vector2(-3f, 4f)
		};
		if (side == 1) at.X = -at.X;
		return NPC.Center + at;
	}

	public override void FindFrame(int frameHeight) {
		NPC.frameCounter++;
		int frame = (int)(NPC.frameCounter / 6) % 4;
		if (IsDying) frame = 6 + (int)(NPC.frameCounter / 5) % 2;
		if (IsFighting && NPC.ai[1] >= CastAt - WindupTicks)
			frame = 4 + (int)PoseOf((int)NPC.ai[2]) * 2;
		else if (IsFighting && LastCast >= 0 && NPC.ai[1] < ReleaseTicks)
			frame = 5 + (int)PoseOf(LastCast) * 2;
		NPC.frame.Y = ((Phase - 1) * FramesPerPhase + frame) * frameHeight;
	}

	private bool Releasing => IsFighting && LastCast >= 0 && NPC.ai[1] < ReleaseTicks;
}

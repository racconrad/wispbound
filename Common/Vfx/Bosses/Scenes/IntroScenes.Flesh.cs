using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class IntroScenes
{
	// For a moment the flesh closes in from all four sides, lashing toward the middle, and draws back.
	public static void WallOfFlesh(IntroStage s) {
		Vector2 middle = new(Main.screenWidth * 0.5f, Main.screenHeight * 0.5f);
		Vector2 half = middle / Main.GameViewMatrix.Zoom.X;
		float reach = s.P(4, 34) * (1f - s.P(105, 134));
		for (int side = 0; side < 4; side++) {
			Vector2 out_ = IntroStage.Around(side * MathHelper.PiOver2, 1f), along = out_.RotatedBy(MathHelper.PiOver2);
			float depth = side % 2 == 0 ? half.X : half.Y, length = side % 2 == 0 ? half.Y : half.X;
			Vector2 edge = middle + out_ * (depth + 90f - 130f * reach);
			for (int i = 0; i < 4; i++) Lash(s, edge + along * (length * (i * 0.5f - 0.75f)), -out_, side * 4 + i, reach);
			s.Flesh(edge, side * MathHelper.PiOver2 + MathHelper.Pi, along, length);
		}
	}

	// A tentacle of the Wall's own chain, swaying as it stretches.
	private static void Lash(IntroStage s, Vector2 root, Vector2 way, int seed, float reach) {
		float length = (150f + IntroStage.Seed(seed) * 190f) * reach;
		Vector2 last = root, side = way.RotatedBy(MathHelper.PiOver2);
		for (int k = 1; k <= 8; k++) {
			float u = k / 8f;
			Vector2 next = root + way * (length * u) + side * (MathF.Sin(s.T * 0.2f + seed + u * 5f) * 45f * u);
			s.Chain("Chain12", last, next);
			last = next;
		}
	}
}

using System;

namespace Wispbound.Common.Town.Routines;

// A ballistic arc between two standing places, in pixels and ticks. Free of game types so it can be tested.
internal readonly struct TownJump
{
	private const float Gravity = 0.35f, Clearance = 12f;
	private readonly float fromX, toX, apex, up, down;
	public readonly int Ticks;

	public TownJump(float fromX, float fromY, float toX, float toY, int hopTiles) {
		(this.fromX, this.toX) = (fromX, toX);
		apex = Math.Min(fromY, toY) - hopTiles * 16f - Clearance;
		up = MathF.Sqrt(2f * (fromY - apex) / Gravity);
		down = MathF.Sqrt(2f * (toY - apex) / Gravity);
		Ticks = (int)MathF.Ceiling(up + down);
	}

	public (float X, float Y) At(int tick) {
		float share = Math.Clamp(tick / (float)Ticks, 0f, 1f);
		float fromApex = share * (up + down) - up;
		return (fromX + (toX - fromX) * share, apex + 0.5f * Gravity * fromApex * fromApex);
	}
}

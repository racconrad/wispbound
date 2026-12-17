using System;

namespace Wispbound.Common.SuperHot;

internal static class SuperHotRules
{
	// While still, the world gets one tick in this many: it creeps, so nothing can lock up for good.
	public const uint Creep = 20;

	public static bool IsSeed(string text) => string.Equals(text?.Trim(), "SuperHot", StringComparison.OrdinalIgnoreCase);

	public static bool Frozen(bool acting, uint tick) => !acting && tick % Creep != 0;

	// Cursor travel in one frame that lets time run at full pace.
	private const float Full = 6f;

	// How much of a frame's time passes for a cursor that travelled this far.
	public static float Advance(float travelled, float seconds) => seconds * Math.Min(1f, travelled / Full);
}

using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.NPCs.Desert;

/// <summary>Shared solar-time math for Desert noon mechanics (1 in-game hour = 3600 ticks).</summary>
public static class DesertSun
{
	// Covers 4.5-7.5 h into the day (9:00 AM-12:00 PM) plus 1.5 h past Terraria's exact 12:00 PM noon (27000 ticks).
	private const double NoonWindowStart = 16200.0;
	private const double NoonWindowEnd = 32400.0;
	private const double DayStartTicks = 16200.0;   // 4:30 AM
	private const double NightStartTicks = 70200.0; // 7:30 PM
	private const double HalfCycleTicks = 43200.0;  // 12:00 PM
	private const double FullCycleTicks = 86400.0;  // 24 hours

	public static bool IsNoonWindow() => Main.dayTime && Main.time >= NoonWindowStart && Main.time <= NoonWindowEnd;

	/// <summary>Returns 1 at exact noon (12:00 PM), 0 at exact midnight (12:00 AM), continuous across dawn and dusk.</summary>
	public static float NoonFactor() {
		double clock = Main.dayTime
			? DayStartTicks + Main.time
			: (NightStartTicks + Main.time) % FullCycleTicks;
		double distanceFromNoon = Math.Abs(clock - HalfCycleTicks);
		return MathHelper.Clamp((float)(1.0 - distanceFromNoon / HalfCycleTicks), 0f, 1f);
	}

	/// <summary>Scales linearly from 0.80x (-20%) at midnight to 1.40x (+40%) at noon.</summary>
	public static float NoonDamageMultiplier() => MathHelper.Lerp(0.80f, 1.40f, NoonFactor());
}

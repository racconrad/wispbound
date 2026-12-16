using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Moon;

// The night is as bright as its moon: silver when full, deep when new. Light only, nothing else follows the phase.
public class MoonLight : ModSystem
{
	// Dusk and dawn take this long to reach the night's own light.
	private const double Ease = 3600.0;

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		if (!Effects.MoonLight || Main.gameMenu || Main.dayTime || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon) return;
		// Phase 0 is full and 4 is new: steps away from full, either way round.
		int away = Math.Min(Main.moonPhase, 8 - Main.moonPhase);
		float night = (float)Math.Clamp(Math.Min(Main.time, Main.nightLength - Main.time) / Ease, 0.0, 1.0);
		float light = MathHelper.Lerp(1f, 1.35f - away * 0.15f, night);
		Color tone = Color.Lerp(Color.White, away <= 1 ? new Color(225, 235, 255) : new Color(205, 200, 235), night);
		tileColor = Shade(tileColor, tone, light);
		backgroundColor = Shade(backgroundColor, tone, light);
	}

	private static Color Shade(Color color, Color tone, float light) => new(
		(int)Math.Min(255f, color.R * light * tone.R / 255f), (int)Math.Min(255f, color.G * light * tone.G / 255f),
		(int)Math.Min(255f, color.B * light * tone.B / 255f), color.A);
}

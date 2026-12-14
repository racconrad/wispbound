using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Sky;

// Near the sky temple the air itself changes: a shimmer of light drifting up and a faint gold-violet cast on the sky.
public class IriyAmbience : ModSystem
{
	private const float FadeTiles = 70f;
	private static float strength;

	private static float Closeness(Vector2 position) {
		if (!IriySystem.HasTemple) return 0f;
		Rectangle zone = IriySystem.TempleBounds;
		Point tile = position.ToTileCoordinates();
		float dx = Math.Max(Math.Max(zone.Left - tile.X, tile.X - zone.Right), 0);
		float dy = Math.Max(Math.Max(zone.Top - tile.Y, tile.Y - zone.Bottom), 0);
		return MathHelper.Clamp(1f - MathF.Sqrt(dx * dx + dy * dy) / FadeTiles, 0f, 1f);
	}

	public override void PostUpdateEverything() {
		if (Main.dedServ) return;
		strength = MathHelper.Lerp(strength, Closeness(Main.LocalPlayer.Center), 0.03f);
		if (strength < 0.04f) return;
		// Slow rising sparks over the whole screen, like the Shimmer's lake.
		if (Main.rand.NextFloat() < 0.5f * strength) {
			Vector2 at = Main.LocalPlayer.Center + new Vector2(Main.rand.NextFloat(-760f, 760f), Main.rand.NextFloat(-440f, 440f));
			Dust spark = Dust.NewDustPerfect(at, DustID.ShimmerSpark, new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), -Main.rand.NextFloat(0.2f, 0.9f)),
				0, default, Main.rand.NextFloat(0.8f, 1.3f));
			spark.noGravity = true;
		}
	}

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		if (strength < 0.04f) return;
		float pulse = 0.85f + 0.15f * MathF.Sin(Main.GlobalTimeWrappedHourly * 1.4f);
		tileColor = Color.Lerp(tileColor, new Color(255, 226, 200), 0.14f * strength * pulse);
		backgroundColor = Color.Lerp(backgroundColor, new Color(196, 168, 255), 0.22f * strength * pulse);
	}
}

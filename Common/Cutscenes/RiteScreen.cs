using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Cutscenes;

// What the rite does to the viewer's screen: the camera drifts to the place of the rite, and a white flash covers it.
// The show states both every tick; once it stops stating them they lapse.
public sealed class RiteScreen : ModSystem
{
	private static Vector2 focus;
	private static float pull, flash;
	private static uint stamp;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	internal static void Set(Vector2 at, float pulled, float flared) {
		(focus, pull, flash, stamp) = (at, pulled, flared, Main.GameUpdateCount);
	}

	private static bool Live => Main.GameUpdateCount - stamp <= 2;

	public override void ModifyScreenPosition() {
		if (!Live || pull <= 0f || Main.LocalPlayer.dead) return;
		Vector2 size = new(Main.screenWidth, Main.screenHeight);
		Vector2 centered = Vector2.Clamp(focus - size / 2f, new Vector2(16f), new Vector2(Main.maxTilesX, Main.maxTilesY) * 16f - size - new Vector2(16f));
		Main.screenPosition = Vector2.Lerp(Main.screenPosition, centered, pull);
	}

	public override void PostDrawInterface(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) {
		if (!Live || flash <= 0f) return;
		spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), new Rectangle(0, 0, 1, 1),
			Color.White * Math.Min(1f, flash));
	}
}

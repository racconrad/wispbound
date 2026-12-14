using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Temple;

/// <summary>
/// The temple swallows light: lamps reach less and darkness closes around the player. It loosens for the Golem, whose
/// attacks have to be seen, and once the seal is open.
/// </summary>
public class TempleGloom : ModSystem
{
	// World pixels from the player: clear inside the first, fully veiled past the second.
	private const float Clear = 10 * 16f, Veiled = 38 * 16f, Deepest = 0.75f;
	private const int Side = 256;
	private float light = 1f, veil;
	private Texture2D hole;

	public override void ModifyLightingBrightness(ref float scale) {
		Player player = Main.LocalPlayer;
		float target = 1f, shade = 0f;
		if (player.ZoneLihzhardTemple) {
			bool sanctum = StructureRooms.At(player.Center) == RoomKind.Sanctum;
			(target, shade) = TempleUnlock.Dark ? (0.55f, 0f) : NPC.AnyNPCs(NPCID.Golem) ? (0.95f, 0.25f)
				// A woken temple lights itself.
				: TempleSeal.Open ? (0.94f, 0.35f)
				: sanctum ? (0.84f, 0.75f) : (0.78f, 1f);
		}
		light = MathHelper.Lerp(light, target, 0.04f);
		veil = MathHelper.Lerp(veil, shade, 0.03f);
		scale *= light;
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) =>
		layers.Insert(0, new LegacyGameInterfaceLayer("Wispbound: Temple Veil", Draw, InterfaceScaleType.None));

	private bool Draw() {
		if (veil < 0.02f)
			return true;
		hole ??= Hole();
		float zoom = Main.GameViewMatrix.Zoom.X;
		Vector2 center = Vector2.Transform(Main.LocalPlayer.Center - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix);
		int half = (int)(Veiled * zoom), size = half * 2;
		var square = new Rectangle((int)center.X - half, (int)center.Y - half, size, size);
		Color dark = Color.White * (veil * Deepest);
		Main.spriteBatch.Draw(hole, square, dark);
		// Everything past the gradient.
		Color flat = Color.Black * (veil * Deepest);
		Fill(new Rectangle(0, 0, Main.screenWidth, square.Top), flat);
		Fill(new Rectangle(0, square.Bottom, Main.screenWidth, Main.screenHeight - square.Bottom), flat);
		Fill(new Rectangle(0, square.Top, square.Left, size), flat);
		Fill(new Rectangle(square.Right, square.Top, Main.screenWidth - square.Right, size), flat);
		return true;
	}

	private static void Fill(Rectangle area, Color color) {
		if (area.Width > 0 && area.Height > 0)
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, area, new Rectangle(0, 0, 1, 1), color);
	}

	private static Texture2D Hole() {
		var texture = new Texture2D(Main.graphics.GraphicsDevice, Side, Side);
		var pixels = new Color[Side * Side];
		for (int i = 0; i < pixels.Length; i++) {
			float x = (i % Side + 0.5f) / Side * 2f - 1f, y = (i / Side + 0.5f) / Side * 2f - 1f;
			float far = MathHelper.Clamp(((float)Math.Sqrt(x * x + y * y) - Clear / Veiled) / (1f - Clear / Veiled), 0f, 1f);
			pixels[i] = new Color(0, 0, 0, (int)(255 * MathHelper.SmoothStep(0f, 1f, far)));
		}
		texture.SetData(pixels);
		return texture;
	}

	public override void Unload() {
		Texture2D old = hole;
		if (old != null)
			Main.QueueMainThreadAction(old.Dispose);
	}
}

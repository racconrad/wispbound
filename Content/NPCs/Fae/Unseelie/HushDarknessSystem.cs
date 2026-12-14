using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

// Client-side radial darkness overlay while a Crystal Guardian fights within 20 tiles of the local player.
public class HushDarknessSystem : ModSystem
{
	private const float MaxDist = 320f; // 20 tiles
	private float _strength;
	private Texture2D _vignette;

	public override void Unload() {
		Texture2D tex = _vignette;
		_vignette = null;
		if (tex != null && !tex.IsDisposed)
			Main.QueueMainThreadAction(() => { if (!tex.IsDisposed) tex.Dispose(); });
	}

	public override void PostUpdateEverything() {
		if (Main.dedServ || Main.gameMenu || Main.LocalPlayer == null) {
			_strength = 0f;
			return;
		}
		float target = 0f;
		Vector2 pPos = Main.LocalPlayer.Center;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.ModNPC is not Guardians.CrystalGuardian { IsFighting: true })
				continue;
			float d = Vector2.Distance(npc.Center, pPos);
			if (d <= MaxDist) {
				float s = MathHelper.Clamp(1.2f - d / MaxDist * 0.65f, 0.55f, 1f);
				if (s > target)
					target = s;
			}
		}
		_strength = MathHelper.Lerp(_strength, target, 0.08f);
		if (_strength < 0.005f)
			_strength = 0f;
	}

	public override void ModifyLightingBrightness(ref float scale) {
		if (!Main.dedServ && _strength > 0f)
			scale *= 1f - 0.25f * _strength;
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		if (Main.dedServ || _strength <= 0.01f)
			return;
		int idx = layers.FindIndex(l => l.Name.Equals("Vanilla: Interface Logic 1"));
		if (idx < 0)
			idx = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));
		if (idx < 0)
			return;
		layers.Insert(idx, new LegacyGameInterfaceLayer(
			"Wispbound: Crystal Darkness",
			() => { DrawDarknessOverlay(); return true; },
			InterfaceScaleType.None));
	}

	private void DrawDarknessOverlay() {
		if (Main.gameMenu || Main.LocalPlayer == null || _strength <= 0.01f)
			return;
		EnsureVignette();
		if (_vignette == null || _vignette.IsDisposed)
			return;

		SpriteBatch sb = Main.spriteBatch;
		Vector2 center = Vector2.Transform(Main.LocalPlayer.Center - Main.screenPosition, Main.GameViewMatrix.TransformationMatrix);
		float radius = MathHelper.Lerp(320f, 190f, _strength) * Main.GameViewMatrix.Zoom.X;
		int r = (int)MathF.Ceiling(radius);
		Rectangle box = new((int)center.X - r, (int)center.Y - r, r * 2, r * 2);

		Color tint = new Color(12, 8, 24) * (_strength * 0.82f);
		Texture2D px = TextureAssets.MagicPixel.Value;
		sb.Draw(_vignette, box, tint);

		int sw = Main.screenWidth;
		int sh = Main.screenHeight;
		if (box.Top > 0)
			sb.Draw(px, new Rectangle(0, 0, sw, box.Top), tint);
		if (box.Bottom < sh)
			sb.Draw(px, new Rectangle(0, box.Bottom, sw, sh - box.Bottom), tint);
		if (box.Left > 0)
			sb.Draw(px, new Rectangle(0, Math.Max(0, box.Top), box.Left, Math.Min(sh, box.Bottom) - Math.Max(0, box.Top)), tint);
		if (box.Right < sw)
			sb.Draw(px, new Rectangle(box.Right, Math.Max(0, box.Top), sw - box.Right, Math.Min(sh, box.Bottom) - Math.Max(0, box.Top)), tint);
	}

	private void EnsureVignette() {
		if (_vignette != null && !_vignette.IsDisposed)
			return;
		const int size = 128;
		_vignette = new Texture2D(Main.graphics.GraphicsDevice, size, size);
		Color[] data = new Color[size * size];
		float half = (size - 1) * 0.5f;
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float dx = (x - half) / half;
				float dy = (y - half) / half;
				float dist = MathF.Sqrt(dx * dx + dy * dy);
				float a = MathHelper.Clamp((dist - 0.28f) / 0.72f, 0f, 1f);
				a = a * a * (3f - 2f * a);
				byte b = (byte)(a * 255f);
				data[y * size + x] = new Color(b, b, b, b);
			}
		}
		_vignette.SetData(data);
	}
}

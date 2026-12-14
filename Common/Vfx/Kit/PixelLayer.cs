using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx.Kit;

// Draws particles and queued effects at half resolution and scales them back up with point sampling, so thin shapes
// (arcs, trails, rings) get the same chunky 2x pixels as the sprites. Actions queued during frame N are
// rendered at the start of frame N+1, which is why they receive the screen position at render time.
// If anything goes wrong the layer switches itself off and effects are drawn directly instead.
public sealed class PixelLayer : ModSystem
{
	private const int Scale = 2;
	private const int MaxQueued = 1500;
	private static readonly List<Action<SpriteBatch, Vector2>> Pending = new();
	// Reused every frame instead of copying the queue to a new array.
	private static readonly List<Action<SpriteBatch, Vector2>> Drawing = new();
	// Light added to the screen without covering it, which is what additive blending does when drawn directly.
	private static readonly BlendState AddLight = new() {
		ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.One,
		AlphaSourceBlend = Blend.Zero, AlphaDestinationBlend = Blend.One
	};
	private static RenderTarget2D target, lights;
	private static bool hasContent, hasLights;
	// The layer is rendered before the camera moves; it is shifted by the difference when shown.
	private static Vector2 renderedAt;
	private static bool failed;
	private static Mod owner;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void Load() {
		owner = Mod;
		On_Main.CheckMonoliths += Render;
		On_Main.DrawDust += Composite;
	}

	public override void Unload() {
		On_Main.CheckMonoliths -= Render;
		On_Main.DrawDust -= Composite;
		Pending.Clear();
		RenderTarget2D old = target, oldLights = lights;
		target = lights = null;
		if (old != null)
			Main.QueueMainThreadAction(() => { old.Dispose(); oldLights?.Dispose(); });
	}

	// False after a rendering error: everything is then drawn directly.
	public static bool Working => !failed;

	// The action draws with world position minus the screen position it is given.
	public static void Submit(Action<SpriteBatch, Vector2> draw) {
		if (Main.dedServ || Main.gameMenu)
			return;
		if (failed) {
			draw(Main.spriteBatch, Main.screenPosition);
			return;
		}
		if (Pending.Count < MaxQueued)
			Pending.Add(draw);
	}

	private static void Render(On_Main.orig_CheckMonoliths orig) {
		orig();
		if (Main.dedServ || failed || Main.gameMenu) {
			Pending.Clear();
			return;
		}
		hasContent = false;
		if (Pending.Count == 0 && !WispParticleHost.Any)
			return;
		GraphicsDevice device = Main.instance.GraphicsDevice;
		try {
			int width = Math.Max(1, Main.screenWidth / Scale), height = Math.Max(1, Main.screenHeight / Scale);
			if (target == null || target.IsDisposed || target.Width != width || target.Height != height) {
				target?.Dispose();
				lights?.Dispose();
				target = new RenderTarget2D(device, width, height, false, SurfaceFormat.Color, DepthFormat.None);
				lights = new RenderTarget2D(device, width, height, false, SurfaceFormat.Color, DepthFormat.None);
			}
			Matrix half = Matrix.CreateScale(1f / Scale);
			renderedAt = Main.screenPosition;
			device.SetRenderTarget(target);
			device.Clear(Color.Transparent);
			WispParticleHost.DrawLayer(BlendState.AlphaBlend, SamplerState.LinearClamp, half);
			// Taken after the particles, because some of them queue shapes of their own while drawing.
			Drawing.Clear();
			Drawing.AddRange(Pending);
			Pending.Clear();
			SpriteBatch batch = Main.spriteBatch;
			batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None,
				RasterizerState.CullNone, null, half);
			foreach (Action<SpriteBatch, Vector2> action in Drawing)
				action(batch, Main.screenPosition);
			batch.End();
			// Most frames have no glowing particles: the second surface is then neither cleared nor composited.
			hasLights = WispParticleHost.HasAdditive;
			if (hasLights) {
				device.SetRenderTarget(lights);
				device.Clear(Color.Transparent);
				WispParticleHost.DrawLayer(BlendState.Additive, SamplerState.LinearClamp, half);
			}
			device.SetRenderTarget(null);
			hasContent = true;
		}
		catch (Exception exception) {
			failed = true;
			Pending.Clear();
			owner?.Logger.Error("PixelLayer disabled after an error", exception);
			try { device.SetRenderTarget(null); } catch (Exception) { /* nothing left to restore */ }
		}
	}

	private static void Composite(On_Main.orig_DrawDust orig, Main self) {
		orig(self);
		if (Main.dedServ || !hasContent || failed || target == null || target.IsDisposed)
			return;
		Show(target, BlendState.AlphaBlend);
		if (hasLights) Show(lights, AddLight);
	}

	private static void Show(RenderTarget2D layer, BlendState blend) {
		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, blend, SamplerState.PointClamp, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		Vector2 shift = renderedAt - Main.screenPosition;
		shift = new Vector2(MathF.Round(shift.X), MathF.Round(shift.Y));
		batch.Draw(layer, shift, null, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
		batch.End();
	}
}

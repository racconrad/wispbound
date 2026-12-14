using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx.Kit;

// Luminance's stock manager requires an atlas even for particles with custom Draw overrides.
public sealed class WispParticleHost : ModSystem
{
	private const int Capacity = 256;
	private static readonly WispParticle[] Particles = new WispParticle[Capacity];
	private static int count;
	private static bool loaded;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void Load() {
		loaded = true;
		On_Main.DrawDust += DrawParticles;
	}

	public override void Unload() {
		On_Main.DrawDust -= DrawParticles;
		loaded = false;
		Clear();
	}

	public override void OnWorldUnload() => Clear();

	private static void Clear() {
		Array.Clear(Particles);
		count = 0;
	}

	internal static bool Add(WispParticle particle) {
		// What is born off screen is never seen: it takes no slot and no time.
		if (!loaded || Main.dedServ || count >= Capacity || !VfxArt.Visible(particle.Position, 360f) || !Config.Effects.Roll()) return false;
		particle.Time = 0;
		particle.Emitted = true;
		Particles[count++] = particle;
		return true;
	}

	public override void PostUpdateDusts() {
		if (Main.gameMenu) { Clear(); return; }
		for (int i = count - 1; i >= 0; i--) {
			WispParticle particle = Particles[i];
			if (particle.Time >= particle.Lifetime || !VfxArt.Visible(particle.Position, 360f)) {
				Particles[i] = Particles[--count];
				Particles[count] = null;
				continue;
			}
			particle.Update();
			particle.Move();
			particle.Rotation += particle.RotationSpeed;
			particle.Time++;
		}
	}

	internal static bool Any => count > 0 && !Main.gameMenu;

	internal static bool HasAdditive {
		get {
			for (int i = 0; i < count; i++)
				if (Particles[i].BlendState == BlendState.Additive) return true;
			return false;
		}
	}

	// PixelLayer draws the particles so they share the sprites' pixel size; this runs only if that layer failed.
	private static void DrawParticles(On_Main.orig_DrawDust orig, Main self) {
		orig(self);
		if (Main.dedServ || Main.gameMenu || count == 0 || PixelLayer.Working) return;
		DrawLayer(BlendState.AlphaBlend, Main.DefaultSamplerState, Main.GameViewMatrix.TransformationMatrix);
		DrawLayer(BlendState.Additive, Main.DefaultSamplerState, Main.GameViewMatrix.TransformationMatrix);
	}

	internal static void DrawLayer(BlendState blend, SamplerState sampler, Matrix transform) {
		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, blend, sampler, DepthStencilState.None, RasterizerState.CullNone, null, transform);
		for (int i = 0; i < count; i++) {
			WispParticle particle = Particles[i];
			if (particle.BlendState == blend && VfxArt.Visible(particle.Position, 300f)) particle.Draw(batch);
		}
		batch.End();
	}
}

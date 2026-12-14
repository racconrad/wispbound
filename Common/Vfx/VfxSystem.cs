using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx;

public sealed class VfxSystem : ModSystem
{
	private static VfxSystem instance;
	private readonly VfxBurst bursts = new();

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void Load() => instance = this;

	public override void PostSetupContent() {
		VfxTextures.Preload(Mod);
		Shine.Warm(Mod);
	}

	public override void Unload() {
		VfxTrails.Clear();
		instance = null;
	}

	public override void OnWorldUnload() {
		bursts.Clear();
		VfxTrails.Clear();
	}

	public override void PostUpdateEverything() => bursts.Update();

	internal static void Play(Vector2 center, Color color, float radius, VfxBeat beat, VfxStyle style = VfxStyle.Default) {
		if (instance == null || Main.dedServ) return;
		if (VfxArt.Visible(center, radius + 120f))
			instance.bursts.Add(center, color, radius, beat, style);
	}

	public override void PostDrawTiles() {
		if (!bursts.Active) return;

		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState,
			DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
		bursts.Draw(batch);
		batch.End();
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx;

// Runtime wrappers over vanilla TextureAssets (Extra, Flames, Projectile) and HallowBoss shimmer.
internal static class VfxTextures
{
	public static void Preload(Mod mod) {
		if (Main.dedServ) return;
		LoadExtra(50);
		LoadExtra(91);
		LoadExtra(98);
		LoadExtra(174);
		LoadExtra(197);
		LoadFlame(0);
		LoadFlame(5);
		Main.instance.LoadProjectile(ProjectileID.RainbowCrystalExplosion);
		Main.instance.LoadProjectile(ProjectileID.CultistBossLightningOrb);
		PreloadOwn(mod);
	}

	// Effect sheets and part art are otherwise read from disk on first use, in the middle of a fight.
	private static void PreloadOwn(Mod mod) {
		foreach (string file in mod.GetFileNames())
			if (file.EndsWith(".rawimg"))
				ModContent.Request<Texture2D>($"{mod.Name}/{file[..^".rawimg".Length]}", AssetRequestMode.AsyncLoad);
	}

	private static void LoadExtra(int id) {
		if (!TextureAssets.Extra[id].IsLoaded)
			Main.Assets.Request<Texture2D>($"Images/Extra_{id}", AssetRequestMode.AsyncLoad);
	}

	private static void LoadFlame(int id) {
		if (!TextureAssets.Flames[id].IsLoaded)
			Main.Assets.Request<Texture2D>($"Images/Flame_{id}", AssetRequestMode.AsyncLoad);
	}

	private static Asset<Texture2D> softGlow;

	public static Asset<Texture2D> SoftGlow =>
		softGlow ??= ModContent.Request<Texture2D>("Wispbound/Assets/Vfx/SoftGlow", AssetRequestMode.ImmediateLoad);

	// Kept small and faint on purpose, like vanilla's own glows: big soft balls of light read as a cheap "globe".
	public static void Bloom(SpriteBatch batch, Vector2 pos, Color color, float radius, float strength) =>
		DrawAsset(batch, SoftGlow, pos, color, 0f, new Vector2(radius * 1.1f), strength * 0.45f);

	public static void Vortex(SpriteBatch batch, Vector2 pos, Color color, float angle, float radius, float strength) =>
		DrawAsset(batch, TextureAssets.Extra[50], pos, color, angle, new Vector2(radius * 2f), strength);

	public static void Lance(SpriteBatch batch, Vector2 pos, Color color, float angle, Vector2 size, float strength) =>
		DrawAsset(batch, TextureAssets.Extra[91], pos, color, angle, size, strength);

	public static void FlameAura(SpriteBatch batch, int flameIndex, Vector2 pos, Color color, float angle, float scale, float strength) {
		if (strength <= 0f) return;
		Asset<Texture2D> asset = TextureAssets.Flames[flameIndex];
		if (!asset.IsLoaded) { LoadFlame(flameIndex); return; }
		Texture2D tex = asset.Value;
		Color light = new Color(color.R, color.G, color.B, 0) * strength;
		batch.Draw(tex, pos, null, light, angle, tex.Size() * 0.5f, scale, SpriteEffects.None, 0f);
	}

	public static void ProjGlow(SpriteBatch batch, int projId, Vector2 pos, Color color, float angle, float scale, float strength) {
		if (strength <= 0f) return;
		Asset<Texture2D> asset = TextureAssets.Projectile[projId];
		if (!asset.IsLoaded) { Main.instance.LoadProjectile(projId); return; }
		Texture2D tex = asset.Value;
		int frames = Main.projFrames[projId] > 0 ? Main.projFrames[projId] : 1;
		Rectangle rect = tex.Frame(1, frames, 0, (int)(Main.GameUpdateCount / 5 % (ulong)frames));
		Color light = new Color(color.R, color.G, color.B, 0) * strength;
		batch.Draw(tex, pos, rect, light, angle, rect.Size() * 0.5f, scale, SpriteEffects.None, 0f);
	}

	public static void HallowShimmerRing(SpriteBatch batch, Vector2 pos, Color color, float angle, float radius, float strength) {
		if (strength <= 0f || !GameShaders.Misc.ContainsKey("HallowBoss")) return;
		Asset<Texture2D> asset = TextureAssets.Extra[174];
		if (!asset.IsLoaded) return;
		Texture2D tex = asset.Value;
		Vector2 dims = tex.Size();
		Color tint = new Color(color.R, color.G, color.B, 0) * strength;
		var data = new DrawData(tex, pos, null, tint, angle, dims * 0.5f, new Vector2(radius * 2f) / dims, SpriteEffects.None, 0);

		batch.End();
		batch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp,
			DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		GameShaders.Misc["HallowBoss"].Apply(data);
		data.Draw(batch);
		Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		batch.End();
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState,
			DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
	}

	private static void DrawAsset(SpriteBatch batch, Asset<Texture2D> asset, Vector2 pos, Color color, float angle, Vector2 size, float strength) {
		if (strength <= 0f || !asset.IsLoaded) return;
		Texture2D tex = asset.Value;
		Vector2 dims = tex.Size();
		Color light = new Color(color.R, color.G, color.B, 0) * strength;
		batch.Draw(tex, pos, null, light, angle, dims * 0.5f, size / dims, SpriteEffects.None, 0f);
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Wispbound.Common.Moon;

namespace Wispbound.Common.Systems.Sky.Weather;

// Clouds drifting across the whole sky: a few pale ones on a clear day, a grey cover in rain, black ones in a sky storm.
internal sealed class CloudSky : CustomSky
{
	private const int Fair = 9, Rainy = 24, Stormy = 30, Shapes = 9;
	private bool active;

	public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth) {
		// The farthest layer only: mountains and terrain stay in front.
		if (maxDepth < float.MaxValue || minDepth >= float.MaxValue || Main.screenPosition.Y > Main.worldSurface * 16.0) return;
		float storm = SkyWeather.Storm, rain = Math.Max(Main.cloudAlpha, storm), flash = SkyWeather.Flash;
		if (storm > 0f)
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
				new Rectangle(0, 0, 1, 1), Color.Lerp(new Color(6, 7, 16), new Color(120, 140, 190), flash * 0.5f) * (0.82f * storm));
		if (SkyWeather.Starry > 0f) StarSky.Draw(spriteBatch, SkyWeather.Starry * (1f - rain * 0.7f));
		float day = Main.dayTime ? 1f : 0.35f;
		Color fair = new Color(235, 242, 255) * (0.5f * day), grey = new Color(96, 104, 126) * (0.4f + 0.45f * day);
		Color tint = Color.Lerp(fair, grey * 0.9f, rain);
		if (BlueMoon.Active) tint = Color.Lerp(tint, new Color(60, 120, 255) * 0.6f, 0.7f);
		Layer(spriteBatch, (int)MathHelper.Lerp(Fair, Rainy, rain), tint, 0, 0.45f);
		if (storm > 0f) {
			Color black = Color.Lerp(new Color(22, 24, 36), new Color(190, 205, 245), flash);
			Layer(spriteBatch, Stormy, black * storm, 57, 0.62f);
		}
	}

	// A fixed scatter carried by the wind and the camera; nothing to keep between frames.
	private static void Layer(SpriteBatch batch, int count, Color color, int salt, float depth) {
		float time = (float)Main.timeForVisualEffects, span = Main.screenWidth + 600f;
		float wind = Main.windSpeedCurrent >= 0f ? 1f : -1f;
		for (int i = 0; i < count; i++) {
			int n = i + salt;
			int shape = n % Shapes;
			var asset = TextureAssets.Cloud[shape];
			if (!asset.IsLoaded) {
				Main.Assets.Request<Texture2D>(asset.Name, AssetRequestMode.AsyncLoad);
				continue;
			}
			Texture2D cloud = asset.Value;
			float speed = 0.12f + Share(n, 3) * 0.35f;
			float x = Share(n, 1) * span + time * speed * wind - Main.screenPosition.X * 0.08f;
			x = (x % span + span) % span - 300f;
			float y = Share(n, 2) * Main.screenHeight * depth - 60f
				- (float)(Main.screenPosition.Y - Main.worldSurface * 16.0 * 0.3) * 0.02f;
			batch.Draw(cloud, new Vector2((int)x, (int)y), null, color, 0f, Vector2.Zero, 1f,
				n % 2 == 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		}
	}

	private static float Share(int index, int salt) => (index * 0.6180339887f * salt + salt * 0.37f + index * index * 0.0113f) % 1f;

	public override void Activate(Vector2 position, params object[] args) => active = true;

	public override void Deactivate(params object[] args) => active = false;

	public override void Reset() => active = false;

	public override bool IsActive() => active;

	public override void Update(GameTime gameTime) { }
}

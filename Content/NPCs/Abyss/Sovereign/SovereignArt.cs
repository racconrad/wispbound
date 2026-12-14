using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Abyss;

// Draws a Sovereign piece: the sprite of its damage state, then its crystals again as an additive glow.
internal static class SovereignArt
{
	private static readonly Dictionary<string, Texture2D> Cache = new();

	public static Texture2D Get(string path, int state, bool glow) {
		string key = path + (state == SovereignRules.Worn ? "_Worn" : state == SovereignRules.Broken ? "_Broken" : "") + (glow ? "_Glow" : "");
		if (!Cache.TryGetValue(key, out Texture2D texture)) {
			texture = ModContent.Request<Texture2D>(key, AssetRequestMode.ImmediateLoad).Value;
			Cache[key] = texture;
		}
		return texture;
	}

	public static void Draw(SpriteBatch batch, Vector2 screenPos, Vector2 center, string path, int state, float rotation,
		SpriteEffects effects, float glow, float opacity = 1f) {
		Texture2D body = Get(path, state, false);
		Vector2 origin = body.Size() * 0.5f;
		Vector2 at = center - screenPos;
		batch.Draw(body, at, null, Color.White * opacity, rotation, origin, 1f, effects, 0f);
		if (glow <= 0f)
			return;
		Texture2D lit = Get(path, state, true);
		float power = glow * opacity;
		batch.Draw(lit, at, null, new Color(power, power, power, 0f), rotation, origin, 1f, effects, 0f);
		// The halo is the same light shifted a few pixels each way.
		Color halo = new(power * 0.2f, power * 0.2f, power * 0.2f, 0f);
		for (int i = 0; i < 4; i++)
			batch.Draw(lit, at + (i * MathHelper.PiOver2).ToRotationVector2() * 4f, null, halo, rotation, origin, 1f, effects, 0f);
	}

	// A luminous echo of the sprite left behind by a fast move.
	public static void Shade(SpriteBatch batch, Vector2 screenPos, Vector2 center, string path, int state, float rotation, float alpha) {
		Texture2D body = Get(path, state, false);
		batch.Draw(body, center - screenPos, null, new Color(60, 190, 235, 0) * alpha, rotation, body.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
	}

	// A flat ellipse of darkness on the floor: stacked one-pixel rows are enough for a soft contact shadow.
	public static void GroundShadow(SpriteBatch batch, Vector2 screenPos, Vector2 floor, float halfWidth, float alpha) {
		if (alpha <= 0.01f)
			return;
		Texture2D pixel = Terraria.GameContent.TextureAssets.MagicPixel.Value;
		const int Rows = 9;
		for (int row = -Rows; row <= Rows; row++) {
			float k = row / (float)Rows;
			float width = halfWidth * System.MathF.Sqrt(1f - k * k);
			batch.Draw(pixel, new Rectangle((int)(floor.X - screenPos.X - width), (int)(floor.Y - screenPos.Y) + row * 2, (int)(width * 2f), 2),
				new Rectangle(0, 0, 1, 1), Color.Black * (alpha * (1f - k * k * 0.6f)));
		}
	}

	// A hit flash: the sprite again in white light.
	public static void Flash(SpriteBatch batch, Vector2 screenPos, Vector2 center, string path, int state, float rotation, float amount) {
		if (amount <= 0.02f)
			return;
		Texture2D body = Get(path, state, false);
		batch.Draw(body, center - screenPos, null, new Color(amount, amount, amount, 0f), rotation, body.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Moon.Ui;

// The vanilla moon at one of its phases. The new moon's frame is empty, so it is the full one in shadow.
internal static class MoonArt
{
	public static void Draw(SpriteBatch sb, int phase, Vector2 center, Color color) => Turned(sb, phase, center, color, 0f);

	public static void Turned(SpriteBatch sb, int phase, Vector2 center, Color color, float rotation) {
		Texture2D moon = TextureAssets.Moon[Main.moonType].Value;
		bool dark = phase == 4;
		Rectangle frame = new(0, (dark ? 0 : phase) * moon.Width, moon.Width, moon.Width);
		Color tint = dark ? new Color(color.R / 5, color.G / 5, color.B / 3, color.A) : color;
		sb.Draw(moon, center, frame, tint, rotation, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}
}

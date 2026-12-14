using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.UI.Chat;

namespace Wispbound.Common.Resonance.Ui
{
	/// <summary>Inline icon in tooltips and chat: [wbr:Haunt], [wbr:SoulRend], [wbr:Codex].</summary>
	public class ResonanceTagHandler : ITagHandler
	{
		private const float Size = 24f;

		private class IconSnippet : TextSnippet
		{
			private readonly Texture2D icon;

			public IconSnippet(Texture2D icon) : base("") {
				this.icon = icon;
				Color = Color.White;
			}

			public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch,
				Vector2 position = default, Color color = default, float scale = 1f) {
				size = new Vector2(Size * scale);
				// Black is the text shadow pass.
				if (!justCheckingString && (color.R | color.G | color.B) != 0)
					ResonanceIcons.Draw(spriteBatch, icon, position + new Vector2(size.X * 0.5f, size.Y * 0.4f),
						size.X, Color.White * (color.A / 255f));
				return true;
			}

			public override float GetStringLength(DynamicSpriteFont font) => Size * Scale;
		}

		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options) =>
			ResonanceIcons.TryGet(text, out Texture2D icon)
				? new IconSnippet(icon) { Text = $"[wbr:{text}]", DeleteWhole = true }
				: new TextSnippet(text, baseColor);
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Events;

/// <summary>The Mill Flood water is drawn only: no tiles or liquids change.</summary>
public class FloodVisualSystem : ModSystem
{
	private const float MaxHeight = 112f;
	private const int Column = 8;

	public override void PostDrawTiles() {
		if (EventSystem.Current != EventId.MillFlood
			|| Vector2.Distance(Main.LocalPlayer.Center, EventSystem.Anchor) > 2000f)
			return;

		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState,
			DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

		Texture2D pixel = TextureAssets.MagicPixel.Value;
		var source = new Rectangle(0, 0, 1, 1);
		float level = EventSystem.Anchor.Y - MaxHeight * EventSystem.Progress;
		int bottom = (int)(EventSystem.Anchor.Y + 32f - Main.screenPosition.Y);
		for (int x = -Column; x < Main.screenWidth + Column; x += Column) {
			float wave = MathF.Sin((x + Main.screenPosition.X) * 0.03f + Main.GlobalTimeWrappedHourly * 3f) * 3f;
			int top = (int)(level + wave - Main.screenPosition.Y);
			if (top >= bottom)
				continue;
			batch.Draw(pixel, new Rectangle(x, top, Column, bottom - top), source, new Color(40, 110, 120) * 0.35f);
			batch.Draw(pixel, new Rectangle(x, top, Column, 2), source, new Color(170, 230, 220) * 0.6f);
		}
		batch.End();
	}
}

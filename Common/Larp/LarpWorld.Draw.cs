using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.Larp;

public partial class LarpWorld
{
	internal static Color Tint(LarpClass pick) => pick switch {
		LarpClass.Warrior => new Color(255, 110, 70),
		LarpClass.Ranger => new Color(110, 230, 120),
		LarpClass.Mage => new Color(120, 150, 255),
		_ => new Color(210, 120, 255),
	};

	public override void PostDrawTiles() {
		if (!On || Main.gameMenu || Main.LocalPlayer.GetModPlayer<LarpPlayer>().Class != LarpClass.None) return;
		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		for (LarpClass pick = LarpClass.Warrior; pick <= LarpClass.Summoner; pick++) {
			Rectangle area = Pillar(pick);
			Vector2 at = new(area.Center.X, area.Y + 36f + MathF.Sin(Main.GameUpdateCount * 0.05f + (int)pick) * 4f);
			at -= Main.screenPosition;
			int item = LarpPlayer.Kit(pick)[0].Type;
			Main.instance.LoadItem(item);
			Texture2D texture = TextureAssets.Item[item].Value;
			VfxTextures.Bloom(batch, at, Tint(pick), 56f, 0.55f);
			batch.Draw(texture, at, null, Color.White, 0f, texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
			string name = Language.GetTextValue("Mods.Wispbound.Larp.Name." + pick);
			Vector2 size = FontAssets.MouseText.Value.MeasureString(name) * 0.8f;
			Utils.DrawBorderString(batch, name, at - new Vector2(size.X / 2f, 46f), Tint(pick), 0.8f);
		}
		batch.End();
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Moon.Ui;

// While the blessing circle is open, what the moon can transmute right now glows in the inventory.
public class MoonGlow : GlobalItem
{
	public override bool PreDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame,
		Color drawColor, Color itemColor, Vector2 origin, float scale) {
		if (!Main.LocalPlayer.GetModPlayer<MoonAltarPlayer>().Open || !MoonTransmutation.Offers(item, out _, out _))
			return true;
		Texture2D texture = TextureAssets.Item[item.type].Value;
		float pulse = 0.55f + 0.35f * MathF.Sin(Main.GlobalTimeWrappedHourly * 5f);
		for (int i = 0; i < 8; i++)
			spriteBatch.Draw(texture, position + (i * MathHelper.PiOver4).ToRotationVector2() * 2f, frame,
				new Color(150, 190, 255, 0) * pulse, 0f, origin, scale, SpriteEffects.None, 0f);
		return true;
	}
}

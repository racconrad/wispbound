using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The crystal's mana bar and its slots, drawn with the game's own inventory art.
internal static class EterniaWidgets
{
	private const float IconSize = 32f;
	private const int Cells = 10;
	private static float shown;

	internal static void Label(SpriteBatch sb, string text, Vector2 at, Color color, float scale = 0.85f) =>
		Utils.DrawBorderString(sb, text, at, color, scale, 0.5f);

	// A small segmented bar led by the mana crystal; the numbers show on hover.
	// The fill eases to the real value and what was just spent lingers pale behind it.
	internal static void ManaBar(SpriteBatch sb, Rectangle back, float mana, int max, string text) {
		shown = MathHelper.Lerp(shown, mana, 0.08f);
		Fill(sb, back, new Color(15, 15, 35) * 0.9f);
		int step = (back.Width - 2) / Cells;
		for (int i = 0; i < Cells; i++) {
			Rectangle cell = new(back.X + 2 + i * step, back.Y + 2, step - 2, back.Height - 4);
			int Width(float value) => (int)(cell.Width * MathHelper.Clamp(value / max * Cells - i, 0f, 1f));
			Fill(sb, cell with { Width = Width(Math.Max(shown, mana)) }, new Color(200, 215, 255) * 0.5f);
			int real = Width(Math.Min(shown, mana));
			Fill(sb, cell with { Width = real }, new Color(80, 120, 250));
			Fill(sb, cell with { Width = real, Height = 2 }, new Color(140, 180, 255));
		}
		Icon(sb, ItemID.DD2EnergyCrystal, new Vector2(back.X - 12, back.Center.Y), 1f, Color.White);
		if (back.Contains(Main.mouseX, Main.mouseY)) Main.instance.MouseText(text);
	}

	// item 0 draws no sprite. cooling and active are what is left of each timer, from 1 to 0. True when clicked.
	internal static bool Slot(SpriteBatch sb, Rectangle area, int item, bool enabled, Color tint,
		float cooling = 0f, float active = 0f, string corner = null) {
		bool over = area.Contains(Main.mouseX, Main.mouseY);
		Color back = over && enabled ? Color.Lerp(Color.White, tint, 0.5f) : Color.White * (enabled ? 0.85f : 0.5f);
		sb.Draw(TextureAssets.InventoryBack.Value, area, back);
		if (item > 0) Icon(sb, item, area.Center.ToVector2(), area.Width / 44f, enabled ? Color.White : new Color(90, 90, 110));
		if (cooling > 0f) {
			int height = (int)((area.Height - 6) * MathHelper.Clamp(cooling, 0f, 1f));
			Fill(sb, new Rectangle(area.X + 3, area.Bottom - 3 - height, area.Width - 6, height), Color.Black * 0.55f);
		}
		if (active > 0f) Fill(sb, new Rectangle(area.X + 4, area.Bottom - 6, (int)((area.Width - 8) * active), 3), tint);
		if (corner != null) Label(sb, corner, new Vector2(area.Right - 10, area.Bottom - 18), Color.White, 0.7f);
		if (!over) return false;
		Main.LocalPlayer.mouseInterface = true;
		if (!enabled || !Main.mouseLeft || !Main.mouseLeftRelease) return false;
		Main.mouseLeftRelease = false;
		SoundEngine.PlaySound(SoundID.MenuTick);
		return true;
	}

	// Big sprites shrink to fit, as they do in the inventory.
	private static void Icon(SpriteBatch sb, int item, Vector2 center, float size, Color color) {
		Main.instance.LoadItem(item);
		Texture2D texture = TextureAssets.Item[item].Value;
		Rectangle frame = Main.itemAnimations[item]?.GetFrame(texture) ?? texture.Frame();
		float scale = Math.Min(1f, IconSize / Math.Max(frame.Width, frame.Height)) * size;
		sb.Draw(texture, center, frame, color, 0f, frame.Size() / 2f, scale, SpriteEffects.None, 0f);
	}

	private static void Fill(SpriteBatch sb, Rectangle area, Color color) => sb.Draw(TextureAssets.MagicPixel.Value, area, color);
}

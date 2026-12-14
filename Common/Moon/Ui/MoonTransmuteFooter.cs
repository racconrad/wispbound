using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Wispbound.Common.Ui;
using Wispbound.Content.Items.Crystals;

namespace Wispbound.Common.Moon.Ui;

// The bottom of the blessing panel while it holds a mirror.
internal static class MoonTransmuteFooter
{
	private static readonly Color Silver = new(190, 210, 255), Gold = new(255, 214, 130);

	// What cannot be blessed only transmutes; a weapon shows its transmutation until a moon is picked for it.
	internal static bool Applies(MoonAltarPlayer altar) =>
		!altar.Offered.IsAir && (!altar.Offered.TryGetGlobalItem(out MoonBlessing _)
			|| altar.Chosen == Blessing.None && MoonTransmutation.Offers(altar.Offered, out _, out _));

	internal static void Draw(SpriteBatch sb, Player player, MoonAltarPlayer altar, Rectangle panel, UiSparks sparks) {
		Vector2 at = new(panel.Center.X, panel.Y + 328);
		bool offers = MoonTransmutation.Offers(altar.Offered, out int result, out int price);
		Text(sb, Get(offers ? "TransmuteName" : "Transmuted"), at, Silver, 0.95f);
		if (!offers) return;
		Text(sb, Language.GetTextValue("Mods.Wispbound.Moon.TransmuteHint", Lang.GetItemNameValue(result)), at + new Vector2(0f, 26f),
			Color.White, 0.72f);
		Text(sb, Language.GetTextValue("Mods.Wispbound.Moon.PriceLine", price), at + new Vector2(0f, 60f), Gold, 0.72f);

		Rectangle button = new(panel.Center.X - 80, panel.Bottom - 52, 160, 40);
		bool can = !altar.RiteRunning && MoonTransmutation.CanPay(player, price);
		bool over = button.Contains(Main.mouseX, Main.mouseY) && !PlayerInput.IgnoreMouseInterface;
		CrystalPanelArt.Background(sb, button);
		Text(sb, Get("Transmute"), button.Center.ToVector2(), can ? over ? Gold : Silver : Color.Gray, 0.85f);
		if (!over || !Main.mouseLeft || !Main.mouseLeftRelease || altar.RiteRunning) return;
		if (!can) {
			SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.4f, Pitch = -0.7f });
			return;
		}
		sparks.Burst(button.Center.ToVector2(), Gold, 30);
		sparks.Flow(button.Center.ToVector2(), new Vector2(panel.Center.X, panel.Y + 182), Silver, 36);
		altar.Offered = MoonTransmutation.Transmute(player, altar.Offered, result, price, Main.npc[altar.Priestess]);
	}

	private static string Get(string key) => Language.GetTextValue("Mods.Wispbound.Moon." + key);

	private static void Text(SpriteBatch sb, string text, Vector2 at, Color color, float scale) =>
		MoonPanel.Centred(sb, text, at, color, scale);
}

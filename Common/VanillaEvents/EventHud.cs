using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.VanillaEvents;

// What a reworked event shows. Progress below zero draws no bar (vanilla already has one).
internal readonly record struct EventStatus(string Title, string Line, float Progress = -1f);

public class EventHud : ModSystem
{
	private const int Width = 220, Top = 84;

	internal static string Text(string key, params object[] args) => Language.GetTextValue("Mods.Wispbound.Rounds." + key, args);

	internal static void Announce(string key, params object[] args) {
		Color color = new(255, 190, 90);
		NetworkText text = NetworkText.FromKey("Mods.Wispbound.Rounds." + key, args);
		if (Main.netMode == Terraria.ID.NetmodeID.Server) Terraria.Chat.ChatHelper.BroadcastChatMessage(text, color);
		else Main.NewText(text.ToString(), color);
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int at = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
		if (at >= 0) layers.Insert(at, new LegacyGameInterfaceLayer("Wispbound: Event Rounds", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		EventStatus? status = SlimeRainEvent.Status ?? InvasionRounds.Status ?? Eternia.EterniaWaves.Status;
		if (status is not { } shown) return true;
		Vector2 at = new(Main.screenWidth / 2f, Top);
		Utils.DrawBorderString(Main.spriteBatch, shown.Title, at, new Color(255, 210, 120), 1.1f, 0.5f);
		Utils.DrawBorderString(Main.spriteBatch, shown.Line, at + new Vector2(0f, 24f), Color.White, 0.9f, 0.5f);
		if (shown.Progress < 0f) return true;
		Rectangle back = new((int)at.X - Width / 2, Top + 48, Width, 10);
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, back, new Color(20, 20, 35) * 0.8f);
		back.Inflate(-2, -2);
		back.Width = (int)(back.Width * MathHelper.Clamp(shown.Progress, 0f, 1f));
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, back, new Color(110, 200, 255));
		return true;
	}
}

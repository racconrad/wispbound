using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;

namespace Wispbound.Common.Systems;

/// <summary>How the mod talks to players: chat for deliberate lines, a floating popup for everything else.</summary>
internal static class ChatNotice
{
	/// <summary>A line for the whole world, called where the world is decided: the server broadcasts, single player prints.</summary>
	public static void Broadcast(string key, Color color, params object[] args) {
		if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key, args), color);
		else if (Main.netMode == NetmodeID.SinglePlayer) Main.NewText(Language.GetTextValue(key, args), color);
	}

	/// <summary>Floating text over the local player, or over the given area. Never on a dedicated server.</summary>
	public static void Popup(string text, Color color, Rectangle? at = null) {
		if (Main.dedServ || Main.gameMenu) return;
		CombatText.NewText(at ?? Main.LocalPlayer.Hitbox, color, text, true);
	}

	/// <summary>True at most once per interval; the caller keeps the timestamp.</summary>
	public static bool Ready(ref uint last, int ticks) {
		if (last != 0 && Main.GameUpdateCount - last < ticks) return false;
		last = Main.GameUpdateCount;
		return true;
	}
}

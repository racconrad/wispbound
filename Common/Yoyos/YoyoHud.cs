using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Config;

namespace Wispbound.Common.Yoyos;

// Five pips over the wielder, one per loop.
public class YoyoHud : ModSystem
{
	private static readonly Color Lit = new(120, 255, 200), Dark = new(20, 20, 20);

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int world = layers.FindIndex(l => l.Name == "Vanilla: Entity Health Bars");
		if (world >= 0) layers.Insert(world + 1, new LegacyGameInterfaceLayer("Wispbound: Loops", Draw, InterfaceScaleType.Game));
	}

	private static bool Draw() {
		Player player = Main.LocalPlayer;
		YoyoPlayer loops = player.GetModPlayer<YoyoPlayer>();
		if (player.dead || Main.mapFullscreen || !WispboundWorldConfig.Now.YoyoGuard || loops.Loops == 0 && !ItemID.Sets.Yoyo[player.HeldItem.type]) return true;
		Vector2 left = (player.Top + new Vector2(-YoyoRules.MaxCharges * 5f, player.gfxOffY - 28f) - Main.screenPosition).Floor();
		for (int i = 0; i < YoyoRules.MaxCharges; i++) {
			Vector2 at = left + new Vector2(i * 10f, 0f);
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X - 1, (int)at.Y - 1, 8, 8), Dark);
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X, (int)at.Y, 6, 6), i < loops.Loops ? Lit : Dark * 0.6f);
		}
		return true;
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.Wizard;

// The game only names other players: this one writes your own over your head.
public class WizardTag : ModSystem
{
	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int at = layers.FindIndex(layer => layer.Name == "Vanilla: Entity Health Bars");
		if (WizardWorld.On && at >= 0)
			layers.Insert(at, new LegacyGameInterfaceLayer("Wispbound: Wizard Tag", Draw, InterfaceScaleType.Game));
	}

	private static bool Draw() {
		Player player = Main.LocalPlayer;
		if (player.dead) return true;
		string name = WizardNames.Prefix + player.name;
		Vector2 size = FontAssets.MouseText.Value.MeasureString(name) * 0.8f;
		Vector2 at = new Vector2(player.Center.X, player.position.Y + player.gfxOffY - 30f) - Main.screenPosition;
		Utils.DrawBorderString(Main.spriteBatch, name, at - new Vector2(size.X / 2f, 0f), Color.White, 0.8f);
		return true;
	}
}

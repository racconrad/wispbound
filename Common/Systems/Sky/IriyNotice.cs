using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Moon;

namespace Wispbound.Common.Systems.Sky;

// Tells the players there is a temple to look for: when it rises, and on entering a world where it still waits.
public class IriyNotice : ModPlayer
{
	private static readonly Color Gold = new(255, 214, 130);

	private static string Key => "Mods.Wispbound.Night.Temple" + (IriySystem.TempleBounds.Center.X < Main.maxTilesX / 2 ? "West" : "East");

	internal static void Announce() => BlueMoon.Announce(Key, Gold);

	public override void OnEnterWorld() {
		if (IriySystem.TempleBounds.Width > 0 && !IriySystem.downedAlkonostSirin) Main.NewText(Language.GetTextValue(Key), Gold);
	}
}

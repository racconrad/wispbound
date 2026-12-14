using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.Systems;

/// <summary>Tells whoever is creating a world that the mod's structures want room.</summary>
public class WorldSizeAdvice : ModSystem
{
	public override void Load() {
		if (!Main.dedServ)
			On_UIWorldCreation.BuildPage += AddAdvice;
	}

	private static void AddAdvice(On_UIWorldCreation.orig_BuildPage orig, UIWorldCreation self) {
		orig(self);
		// Under the lowest panel the page just built, wherever the game put it.
		float bottom = 0f;
		foreach (UIElement child in self.Children)
			bottom = System.Math.Max(bottom, child.Top.Pixels + child.Height.Pixels);
		var advice = new UIText(Language.GetTextValue("Mods.Wispbound.WorldGen.SizeAdvice"), 0.85f) {
			HAlign = 0.5f,
			TextColor = new Color(255, 214, 120),
		};
		advice.Top.Set(bottom + 6f, 0f);
		self.Append(advice);
	}
}

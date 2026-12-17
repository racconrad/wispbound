using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.SuperHot;

// Red enemies in a world that pales when it holds still.
public class SuperHotRed : GlobalNPC
{
	public override Color? GetAlpha(NPC npc, Color drawColor) =>
		SuperHotWorld.On && !npc.friendly && npc.damage > 0 ? new Color(255, 40, 30, drawColor.A) : null;
}

public class SuperHotPale : ModSystem
{
	private const int Bands = 10;

	private static void Fill(Rectangle area, Color color) =>
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, area, new Rectangle(0, 0, 1, 1), color);

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		if (!SuperHotWorld.On) return;
		layers.Insert(0, new LegacyGameInterfaceLayer("Wispbound: SuperHot Pale", () => {
			float still = SuperHotTime.Stillness;
			if (still < 0.01f) return true;
			Rectangle screen = new(0, 0, Main.screenWidth, Main.screenHeight);
			Fill(screen, Color.White * (0.12f * still));
			// Red creeps in from the edges, strongest at the border.
			for (int i = 0; i < Bands; i++) {
				int w = Main.screenWidth / 40, h = Main.screenHeight / 40;
				Color red = new Color(220, 20, 15) * (0.2f * still * (1f - i / (float)Bands));
				Fill(new Rectangle(0, i * h, Main.screenWidth, h), red);
				Fill(new Rectangle(0, Main.screenHeight - (i + 1) * h, Main.screenWidth, h), red);
				Fill(new Rectangle(i * w, 0, w, Main.screenHeight), red);
				Fill(new Rectangle(Main.screenWidth - (i + 1) * w, 0, w, Main.screenHeight), red);
			}
			return true;
		}, InterfaceScaleType.UI));
	}
}

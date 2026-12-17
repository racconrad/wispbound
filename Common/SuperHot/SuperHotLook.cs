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
	private float pale;

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		if (!SuperHotWorld.On) return;
		layers.Insert(0, new LegacyGameInterfaceLayer("Wispbound: SuperHot Pale", () => {
			pale = MathHelper.Lerp(pale, SuperHotTime.Frozen ? 0.22f : 0f, 0.12f);
			if (pale > 0.01f)
				Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
					new Rectangle(0, 0, 1, 1), Color.White * pale);
			return true;
		}, InterfaceScaleType.UI));
	}
}

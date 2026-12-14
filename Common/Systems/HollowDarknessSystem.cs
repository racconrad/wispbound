using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;

namespace Wispbound.Common.Systems
{
	public class HollowDarknessSystem : ModSystem
	{
		private static bool Active => Main.netMode != NetmodeID.Server && Main.LocalPlayer.InModBiome<HollowDeepBiome>();

		public override void ModifyLightingBrightness(ref float scale) {
			if (Active)
				scale *= 0.75f;
		}

		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
			if (!Active)
				return;
			tileColor = Color.Lerp(tileColor, new Color(100, 75, 135), 0.25f);
			backgroundColor = Color.Lerp(backgroundColor, new Color(40, 24, 60), 0.35f);
		}
	}
}

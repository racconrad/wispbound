using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Boss
{
	public class ElderDarknessSystem : ModSystem
	{
		private static bool Active() {
			if (Main.dedServ || Main.gameMenu) {
				return false;
			}
			int index = NPC.FindFirstNPC(ModContent.NPCType<ElderWisp>());
			return index >= 0 && Main.npc[index].ai[0] == 1f && Main.npc[index].Distance(Main.LocalPlayer.Center) < 3000f;
		}

		public override void ModifyLightingBrightness(ref float scale) {
			if (Active()) {
				scale *= 0.75f;
			}
		}

		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
			if (Active()) {
				tileColor = Color.Lerp(tileColor, new Color(30, 40, 60), 0.65f);
				backgroundColor = Color.Lerp(backgroundColor, new Color(8, 12, 24), 0.7f);
			}
		}
	}
}

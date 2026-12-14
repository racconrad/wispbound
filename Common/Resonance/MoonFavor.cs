using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Resonance
{
	// Each moon phase favors one element until dawn.
	public class MoonFavor : ModSystem
	{
		private bool wasDay = true;

		public static Mark Current => Main.dayTime ? Mark.None : (Mark)(1 + Main.moonPhase % 5);

		public static bool Favors(Mark mark) => mark != Mark.None && mark == Current;

		public override void PostUpdateTime() {
			bool dusk = wasDay && !Main.dayTime;
			wasDay = Main.dayTime;
			if (!dusk || Main.dedServ) return;
			Main.NewText(Language.GetTextValue("Mods.Wispbound.Moon.Favor", ResonanceGuide.MarkName(Current)), Resonance.ColorFor(Current));
			if (Main.bloodMoon)
				Main.NewText(Language.GetTextValue("Mods.Wispbound.Moon.BloodTide"), new Color(255, 70, 70));
		}
	}
}

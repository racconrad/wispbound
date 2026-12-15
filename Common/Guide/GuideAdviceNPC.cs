using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Guide;

// The Guide's Help button gives one hint per press, then a tip, then one of the game's own, and starts over.
public class GuideAdviceNPC : GlobalNPC
{
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.Guide;

	public override bool PreChatButtonClicked(NPC npc, bool firstButton) {
		if (!firstButton) return true;
		Player player = Main.LocalPlayer;
		GuideAdvicePlayer advice = player.GetModPlayer<GuideAdvicePlayer>();
		string subject = GuideAdvice.Subject(player);
		if (advice.HasNews) advice.cursor = 0;
		List<string> hints = GuideAdvice.Hints(subject);
		if (advice.cursor > hints.Count) {
			advice.cursor = 0;
			return true;
		}
		if (advice.cursor < hints.Count) {
			Main.npcChatText = hints[advice.cursor];
			GuideShow.Present(subject);
		}
		else Main.npcChatText = GuideAdvice.Tip(player, advice.tip++);
		advice.cursor++;
		advice.heard = subject ?? "";
		SoundEngine.PlaySound(SoundID.MenuTick);
		return false;
	}
}

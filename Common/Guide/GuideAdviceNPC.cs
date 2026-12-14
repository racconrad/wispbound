using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Guide;

// The Guide's Help button walks through the mod's advice, then gives one vanilla tip and starts over.
public class GuideAdviceNPC : GlobalNPC
{
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.Guide;

	public override bool PreChatButtonClicked(NPC npc, bool firstButton) {
		if (!firstButton) return true;
		GuideAdvicePlayer advice = Main.LocalPlayer.GetModPlayer<GuideAdvicePlayer>();
		List<string> topics = GuideAdvice.Topics(Main.LocalPlayer);
		if (advice.HasNews) advice.cursor = 0;
		if (advice.cursor >= topics.Count) {
			advice.cursor = 0;
			return true;
		}
		string topic = topics[advice.cursor++];
		if (topic == GuideAdvice.CurrentGoal()) advice.heardGoal = topic;
		Main.npcChatText = GuideAdvice.Text(topic);
		SoundEngine.PlaySound(SoundID.MenuTick);
		return false;
	}

	public override void GetChat(NPC npc, ref string chat) {
		if (Main.LocalPlayer.GetModPlayer<GuideAdvicePlayer>().HasNews)
			chat += "\n" + Language.GetTextValue("Mods.Wispbound.Advice.News");
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (npc.IsABestiaryIconDummy || !Main.LocalPlayer.GetModPlayer<GuideAdvicePlayer>().HasNews) return;
		float bob = MathF.Sin(Main.GlobalTimeWrappedHourly * 4f) * 3f;
		Utils.DrawBorderString(spriteBatch, "!", npc.Top - screenPos + new Vector2(0f, -18f + bob), Color.Gold, 1.5f, 0.5f, 0.5f);
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Config;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Moon.Ui;

/// <summary>The priestess's framed portrait beside her dialogue box.</summary>
public class PriestessPortrait : ModSystem
{
	private const int Margin = 8, Gap = 6, ChatTop = 100;

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int dialog = layers.FindIndex(layer => layer.Name == "Vanilla: NPC / Sign Dialog");
		if (dialog >= 0)
			layers.Insert(dialog + 1, new LegacyGameInterfaceLayer("Wispbound: Priestess Portrait", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		Player player = Main.LocalPlayer;
		if (!ModContent.GetInstance<WispboundClientConfig>().PriestessPortrait || player.talkNPC < 0 || string.IsNullOrEmpty(Main.npcChatText)
			|| Main.npc[player.talkNPC].type != ModContent.NPCType<MoonPriestess>())
			return true;
		Texture2D bust = ModContent.Request<Texture2D>("Wispbound/Content/NPCs/Town/MoonPriestess_Portrait").Value;
		int width = bust.Width + Margin * 2, height = bust.Height + Margin;
		int left = Main.screenWidth / 2 - TextureAssets.ChatBack.Width() / 2 - width - Gap;
		Utils.DrawInvBG(Main.spriteBatch, new Rectangle(left, ChatTop, width, height), new Color(56, 66, 130) * 0.9f);
		// The bust is cut flat below, so it rests on the bottom edge of the frame.
		Main.spriteBatch.Draw(bust, new Vector2(left + Margin, ChatTop + Margin), Color.White);
		return true;
	}
}

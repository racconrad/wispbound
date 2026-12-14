using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vanilla.Drops;

// Show the Guide enough fallen stars and he gives the first gear slot; until then he drops a hint now and then.
public class GuideGearGift : GlobalNPC
{
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCID.Guide;

	public override void GetChat(NPC npc, ref string chat) {
		Player player = Main.LocalPlayer;
		GearGiftPlayer gift = player.GetModPlayer<GearGiftPlayer>();
		if (gift.received) return;
		if (player.CountItem(ItemID.FallenStar, GearGiftPlayer.StarsNeeded) >= GearGiftPlayer.StarsNeeded) {
			gift.received = true;
			chat = Language.GetTextValue("Mods.Wispbound.Gift.Received");
			SoundEngine.PlaySound(SoundID.Item4, npc.Center);
			Celebrate(npc.Center);
		}
		else {
			int owned = player.CountItem(ItemID.FallenStar, GearGiftPlayer.StarsNeeded);
			if (owned > 0) chat = Language.GetTextValue("Mods.Wispbound.Gift.Partial", owned, GearGiftPlayer.StarsNeeded);
			else if (Main.rand.NextBool(2))
				chat = Language.GetTextValue(Main.rand.NextBool() ? "Mods.Wispbound.Gift.Hint" : "Mods.Wispbound.Gift.HintStars", GearGiftPlayer.StarsNeeded);
		}
	}

	private static void Celebrate(Vector2 at) {
		new RingParticle(at, new Color(255, 214, 110), 8f, 120f, 26).Emit();
		for (int i = 0; i < 20; i++)
			new RoundGlowParticle(at, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(1.5f, 6f), i % 2 == 0 ? new Color(255, 214, 110) : Color.White, 0.8f, 36).Emit();
	}
}

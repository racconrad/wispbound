using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Fishing;

// Now and then the line brings up something that fights back.
public class FishingCatch : ModPlayer
{
	private const int Odds = 40;

	public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar,
		ref Vector2 sonarPosition) {
		if (!WispboundWorldConfig.Now.FishingMinibosses || attempt.inLava || attempt.inHoney || !Main.rand.NextBool(Odds) || NPC.AnyDanger() || FishedNPC.Out()) return;
		npcSpawn = Player.ZoneBeach ? NPCID.Crab
			: Player.ZoneSnow ? NPCID.IceSlime
			: Player.ZoneRockLayerHeight ? (Main.hardMode ? NPCID.Mimic : NPCID.GiantShelly)
			: Main.hardMode ? NPCID.Mimic : NPCID.Zombie;
		itemDrop = -1;
		CombatText.NewText(Player.Hitbox, new Color(255, 120, 90), Language.GetTextValue("Mods.Wispbound.Fishing.Bite"), true);
	}
}

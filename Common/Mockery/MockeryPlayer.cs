using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.BiomeEvents;
using Wispbound.Common.Moon;

namespace Wispbound.Common.Mockery;

// Some deaths deserve a witness.
public class MockeryPlayer : ModPlayer
{
	private uint slimedAt, guardedAt;
	private int odds;
	private bool metGuardian;

	// Noted as the blow lands: by the time of death its source may have been rewritten.
	public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers) {
		if (npc.aiStyle == NPCAIStyleID.Slime) slimedAt = Main.GameUpdateCount;
		if (npc.type == NPCID.DungeonGuardian) guardedAt = Main.GameUpdateCount;
	}

	private static bool Early => !Main.hardMode && !NPC.downedSlimeKing && !NPC.downedBoss1 && !NPC.downedBoss2
		&& !NPC.downedBoss3 && !NPC.downedQueenBee;

	private static bool EventOn => Main.invasionType > 0 || Main.bloodMoon || Main.eclipse || Main.pumpkinMoon || Main.snowMoon
		|| Main.slimeRain || DD2Event.Ongoing || NPC.LunarApocalypseIsUp || BlueMoon.Active || StarNight.Active || BiomeEventSystem.Active != null;

	private static bool Just(uint at) => at != 0 && Main.GameUpdateCount - at <= 1;

	// Judged here, while the coins are still in the pockets.
	public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource) {
		bool guardian = Just(guardedAt);
		odds = MockeryRules.Odds(Early && Just(slimedAt), NPC.AnyNPCs(NPCID.MoonLordCore), Player.CountItem(ItemID.PlatinumCoin) > 0,
			EventOn, guardian, !metGuardian);
		metGuardian |= guardian;
		return true;
	}

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
		if (Player.whoAmI == Main.myPlayer && !Main.dedServ && Main.rand.NextBool(odds)) MockeryScreen.Laugh();
	}

	public override void SaveData(TagCompound tag) => tag["metGuardian"] = metGuardian;

	public override void LoadData(TagCompound tag) => metGuardian = tag.GetBool("metGuardian");
}

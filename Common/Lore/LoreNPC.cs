using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Lore;

/// <summary>Neighbours let slip the old story: once when the world moves on, now and then after that.</summary>
public class LoreNPC : GlobalNPC
{
	private const int OneIn = 6;

	private static string Who(NPC npc) {
		if (npc.type == ModContent.NPCType<MoonPriestess>()) return "Priestess";
		return npc.type switch {
			NPCID.Guide => "Guide",
			NPCID.Dryad => "Dryad",
			NPCID.ArmsDealer => "Arms",
			NPCID.Wizard => "Wizard",
			NPCID.WitchDoctor => "Witch",
			NPCID.OldMan or NPCID.Clothier => "Old",
			_ => null,
		};
	}

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && Who(entity) != null;

	// What must never be talked over: the Guide's gift and the Priestess's first explanation.
	private static bool Protected(NPC npc, string chat) =>
		chat == Language.GetTextValue("Mods.Wispbound.Gift.Received") || chat == Language.GetTextValue("Mods.Wispbound.Moon.Chat1")
		|| npc.type == NPCID.Guide && !Main.LocalPlayer.GetModPlayer<GearGiftPlayer>().received;

	public override void GetChat(NPC npc, ref string chat) {
		if (Protected(npc, chat)) return;
		string who = Who(npc);
		LorePlayer lore = Main.LocalPlayer.GetModPlayer<LorePlayer>();
		int now = LoreStage.Of(NPC.downedBoss1 || NPC.downedBoss2, NPC.downedBoss3, Main.hardMode, NPC.downedPlantBoss,
			NPC.downedGolemBoss, NPC.downedAncientCultist, NPC.downedMoonlord);
		int told = lore.Told(who);
		if (told < now) {
			lore.Tell(who, now);
			if (LoreLines.Fresh(who, told, now) is { } fresh) chat = fresh;
		}
		else if (Main.rand.NextBool(OneIn) && LoreLines.Any(who, now) is { } line) chat = line;
	}
}

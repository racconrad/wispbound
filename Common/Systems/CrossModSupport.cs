using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Marble;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Items.Sky;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Boss;
using Wispbound.Content.NPCs.Bosses;
using Wispbound.Content.NPCs.Guardians;
using Wispbound.Content.NPCs.Marble.Innocent;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Systems;

/// <summary>Tells the checklist mods about the bosses, the Priestess and the upgrades that are used once.</summary>
public class CrossModSupport : ModSystem
{
	private const string Key = "Mods.Wispbound.CrossMod.";

	public override void PostSetupContent() {
		if (ModLoader.TryGetMod("BossChecklist", out Mod checklist)) Bosses(checklist);
		if (ModLoader.TryGetMod("Census", out Mod census))
			census.Call("TownNPCCondition", ModContent.NPCType<MoonPriestess>(), Language.GetText(Key + "Priestess"));
		if (ModLoader.TryGetMod("Munchies", out Mod munchies)) {
			Once<TributeLantern>(munchies, () => Main.LocalPlayer.GetModPlayer<MoonPurchases>().Lantern);
			Once<TideSeal>(munchies, () => Main.LocalPlayer.GetModPlayer<MoonPurchases>().Seal);
		}
	}

	private void Once<T>(Mod munchies, Func<bool> used) where T : ModItem =>
		munchies.Call("AddSingleConsumable", Mod, "1.4", ModContent.GetInstance<T>(), "player", used);

	// The numbers place each one among the game's bosses: eye 2, queen bee 4, wall 7, the mechs 9 to 11.
	private void Bosses(Mod checklist) {
		Boss(checklist, "UnfinishedTale", 2.5f, () => DownedBossSystem.Downed.Contains("UnfinishedTale"),
			ModContent.ItemType<TornPage>(), ModContent.NPCType<UnfinishedTale>());
		Boss(checklist, "ElderWisp", 4.1f, () => DownedBossSystem.downedElderWisp,
			ModContent.ItemType<SpiritLantern>(), ModContent.NPCType<ElderWisp>());
		Boss(checklist, "ThresholdGuardian", 6.5f, () => DownedBossSystem.downedThreshold,
			ModContent.ItemType<ImpureCoin>(), ModContent.NPCType<ThresholdGuardian>());
		Boss(checklist, "IriySisters", 8.5f, () => IriySystem.downedAlkonostSirin,
			ModContent.ItemType<ChoralFeather>(), ModContent.NPCType<Alkonost>(), ModContent.NPCType<Sirin>());
		Boss(checklist, "LastInnocent", 9.5f, () => DownedBossSystem.Downed.Contains("LastInnocent"),
			ModContent.ItemType<InnocentTear>(), ModContent.NPCType<LastInnocent>());
		Boss(checklist, "HollowSovereign", 11.5f, () => DownedBossSystem.downedHollowSovereign,
			ModContent.ItemType<AbyssalBeacon>(), ModContent.NPCType<HollowSovereign>());
	}

	private void Boss(Mod checklist, string name, float order, Func<bool> downed, int summon, params int[] npcs) =>
		checklist.Call("LogBoss", Mod, name, order, downed, new List<int>(npcs), new Dictionary<string, object> {
			["spawnItems"] = summon,
			["spawnInfo"] = Language.GetText(Key + name)
		});
}

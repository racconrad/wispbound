using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems;

// Bosses waiting for final art: they cannot be summoned, crafted for, bought or met, and the bestiary hides them.
// Delete a line to bring that boss back.
internal static class ShelvedBosses
{
	// boss -> the item that calls it; empty when it only appears on its own
	private static readonly Dictionary<string, string> Bosses = new() {
		["SunkenForeman"] = "CrackedMineLamp",
		["OneEyedLikho"] = "ClosedEyeAmulet",
		["Vodyanoy"] = "DrownedConch",
		["KoscheiDeathless"] = "NeedleEgg",
		["BabaYaga"] = "YagaMortar",
		["ZmeyGorynych"] = "GorynychHorn",
		["ReedBailiff"] = "SluiceKey",
		["HuntMaster"] = "CrackedHuntHorn",
		["Poludnitsa"] = "",
		["RaijuBeast"] = "",
	};

	public static bool Is<T>() where T : ModNPC => Bosses.ContainsKey(ModContent.GetInstance<T>().Name);

	public static bool Npc(int type) => NPCLoader.GetNPC(type) is { } npc && npc.Mod.Name == nameof(Wispbound) && Bosses.ContainsKey(npc.Name);

	public static bool Summon(int type) => ItemLoader.GetItem(type) is { } item && item.Mod.Name == nameof(Wispbound) && Bosses.ContainsValue(item.Name);
}

internal class ShelvedBossNPC : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => lateInstantiation && ShelvedBosses.Npc(npc.type);

	// The last guard: catches every road in, cheat menus included.
	public override bool PreAI(NPC npc) {
		npc.active = false;
		return false;
	}
}

internal class ShelvedBossItem : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation) => lateInstantiation && ShelvedBosses.Summon(item.type);

	public override bool CanUseItem(Item item, Player player) => false;
}

internal class ShelvedBossContent : ModSystem
{
	public override void PostSetupContent() {
		for (int type = NPCID.Count; type < NPCLoader.NPCCount; type++)
			if (ShelvedBosses.Npc(type))
				NPCID.Sets.NPCBestiaryDrawOffset[type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
	}

	public override void PostAddRecipes() {
		for (int i = 0; i < Recipe.numRecipes; i++)
			if (ShelvedBosses.Summon(Main.recipe[i].createItem.type))
				Main.recipe[i].DisableRecipe();
	}
}

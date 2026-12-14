using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance.Ui;
using Wispbound.Common.Systems;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Items.Moon;

namespace Wispbound.Common.Guide;

// What the Guide can say: first the goals still pending in this world, then how the mod's systems work.
public static class GuideAdvice
{
	private const string Root = "Mods.Wispbound.Advice.";

	// In the order a playthrough meets them.
	private static readonly (string Key, Func<bool> Pending)[] Goals = {
		("Eye", () => !NPC.downedBoss1),
		("Oracle", () => NPC.downedBoss1 && !DownedBossSystem.Downed.Contains("UnfinishedTale")),
		("Lantern", () => NPC.downedBoss1 && !DownedBossSystem.downedElderWisp),
		("Keeper", () => !Main.hardMode && !DownedBossSystem.downedThreshold),
		("Wall", () => !Main.hardMode && DownedBossSystem.downedThreshold),
		("Sky", () => Main.hardMode && !IriySystem.downedAlkonostSirin),
		("Mechs", () => Main.hardMode && !Mechs.All),
		("Innocent", () => NPC.downedMechBossAny && !DownedBossSystem.Downed.Contains("LastInnocent")),
		("Sovereign", () => Main.hardMode && !DownedBossSystem.downedHollowSovereign),
		("Plantera", () => Mechs.All && !NPC.downedPlantBoss),
	};

	private static readonly (string Key, Func<Player, bool> Known)[] Tips = {
		("Marks", _ => true),
		("Runes", _ => true),
		("Panel", GearGiftPlayer.Has),
		("Forms", GearGiftPlayer.Has),
		("Lenses", GearGiftPlayer.Has),
		("Sigils", GearGiftPlayer.Has),
		("Shards", GearGiftPlayer.Has),
		("Synergy", GearGiftPlayer.Has),
		("Ranks", GearGiftPlayer.Has),
		("Crescendo", GearGiftPlayer.Has),
		("Cores", _ => true),
		("Veil", _ => NPC.downedBoss1),
		("Moon", _ => Main.hardMode),
		("Tide", _ => Main.hardMode),
		("Challenge", _ => Main.hardMode),
		("Relics", _ => true),
		("Guardians", _ => true),
		("Caves", _ => true),
	};

	// The first pending goal, or null once the list is done.
	public static string CurrentGoal() {
		foreach ((string key, Func<bool> pending) in Goals)
			if (pending()) return key;
		return null;
	}

	public static List<string> Topics(Player player) {
		var topics = new List<string>();
		foreach ((string key, Func<bool> pending) in Goals)
			if (pending()) topics.Add(key);
		foreach ((string key, Func<Player, bool> known) in Tips)
			if (known(player)) topics.Add(key);
		return topics;
	}

	public static string Text(string key) => Language.GetTextValue(Root + key, CodexKey.Bound());
}

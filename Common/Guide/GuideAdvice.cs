using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Systems;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Marble;
using Wispbound.Content.Items.Moon;
using Wispbound.Content.Items.Sky;

namespace Wispbound.Common.Guide;

// What the Guide can say: a few short hints about the next goal, one at a time, and a passing tip.
public static class GuideAdvice
{
	private const string Root = "Mods.Wispbound.Advice.";

	private readonly record struct Goal(string Key, Func<bool> Pending, Func<int> Item);

	// In the order a playthrough meets them.
	private static readonly Goal[] Goals = {
		new("Eye", () => !NPC.downedBoss1, () => ItemID.SuspiciousLookingEye),
		new("Oracle", () => NPC.downedBoss1 && !DownedBossSystem.Downed.Contains("UnfinishedTale"), () => ModContent.ItemType<TornPage>()),
		new("Lantern", () => NPC.downedBoss1 && !DownedBossSystem.downedElderWisp, () => ModContent.ItemType<SpiritLantern>()),
		new("Keeper", () => !Main.hardMode && !DownedBossSystem.downedThreshold, () => ModContent.ItemType<ImpureCoin>()),
		new("Wall", () => !Main.hardMode && DownedBossSystem.downedThreshold, () => ItemID.GuideVoodooDoll),
		new("Sky", () => Main.hardMode && !IriySystem.downedAlkonostSirin, () => ModContent.ItemType<ChoralFeather>()),
		new("Mechs", () => Main.hardMode && !Mechs.All, () => ItemID.MechanicalEye),
		new("Innocent", () => NPC.downedMechBossAny && !DownedBossSystem.Downed.Contains("LastInnocent"), () => ModContent.ItemType<InnocentTear>()),
		new("Sovereign", () => Main.hardMode && !DownedBossSystem.downedHollowSovereign, () => ModContent.ItemType<AbyssalBeacon>()),
		new("Plantera", () => Mechs.All && !NPC.downedPlantBoss, () => ItemID.PlanteraMask),
	};

	private static readonly (string Key, Func<Player, bool> Known)[] Tips = {
		("Marks", GearGiftPlayer.Has),
		("Rarity", GearGiftPlayer.Has),
		("Runes", GearGiftPlayer.Has),
		("Veil", _ => NPC.downedBoss1),
		("Moon", _ => Main.hardMode),
		("Relics", _ => true),
		("Guardians", _ => true),
		("Caves", _ => true),
	};

	// The first pending goal, or null once the list is done.
	public static string CurrentGoal() {
		foreach (Goal goal in Goals)
			if (goal.Pending()) return goal.Key;
		return null;
	}

	// Before he opens the runes he only cares about that; fallen stars in hand change what he says.
	public static string Subject(Player player) {
		if (GearGiftPlayer.Has(player)) return CurrentGoal();
		return player.CountItem(ItemID.FallenStar, GearGiftPlayer.StarsNeeded) >= GearGiftPlayer.StarsNeeded ? "Stars" : "Gift";
	}

	public static int ItemFor(string subject) {
		if (subject is "Gift" or "Stars") return ItemID.FallenStar;
		foreach (Goal goal in Goals)
			if (goal.Key == subject) return goal.Item();
		return ItemID.None;
	}

	// The hints of a subject are numbered from 1.
	public static List<string> Hints(string subject) {
		var hints = new List<string>();
		for (int i = 1; subject != null && Language.Exists(Root + subject + "." + i); i++)
			hints.Add(Text(subject + "." + i));
		return hints;
	}

	public static string Tip(Player player, int turn) {
		var known = new List<string>();
		foreach ((string key, Func<Player, bool> isKnown) in Tips)
			if (isKnown(player)) known.Add(key);
		return Text("Tip." + known[turn % known.Count]);
	}

	public static string Text(string key) => Language.GetTextValue(Root + key);
}

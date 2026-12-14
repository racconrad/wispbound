using System.Collections.Generic;
using Terraria.GameContent.UI;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Town;

internal enum Flourish { Rise, Burst, Fall, Orbit, Puff, Toss }

// Key: localization. Solo and Reply: the emote over their own head. Face: the emote others use to name them.
internal readonly record struct Neighbour(string Key, int Solo, int Reply, int Face, int Dust, Flourish Move);

/// <summary>Who each townsperson is and whom they seek out.</summary>
internal static class Neighbours
{
	private static Dictionary<int, Neighbour> all;
	private static Dictionary<int, int> partners;

	public static bool TryGet(int type, out Neighbour neighbour) => All.TryGetValue(type, out neighbour);

	public static bool TalkedTo(NPC npc) {
		foreach (Player player in Main.ActivePlayers)
			if (player.talkNPC == npc.whoAmI) return true;
		return false;
	}

	public static bool TryPartner(int type, out int partner) {
		if (partners == null) {
			partners = new();
			foreach ((int a, int b) in Pairs()) (partners[a], partners[b]) = (b, a);
		}
		return partners.TryGetValue(type, out partner);
	}

	private static Dictionary<int, Neighbour> All => all ??= new() {
		[NPCID.Guide] = new("Guide", EmoteID.EmoteWink, EmoteID.EmoteHappiness, EmoteID.TownGuide, DustID.YellowStarDust, Flourish.Rise),
		[NPCID.Painter] = new("Painter", EmoteID.EmoteSilly, EmoteID.EmoteNote, EmoteID.TownPainter, DustID.RainbowTorch, Flourish.Burst),
		[NPCID.Merchant] = new("Merchant", EmoteID.ItemGoldpile, EmoteID.EmoteWink, EmoteID.TownMerchant, DustID.GoldCoin, Flourish.Toss),
		[NPCID.Golfer] = new("Golfer", EmoteID.EmoteHappiness, EmoteID.EmoteScowl, EmoteID.TownGolfer, DustID.Cloud, Flourish.Toss),
		[NPCID.Nurse] = new("Nurse", EmoteID.ItemLifePotion, EmoteID.EmoteScowl, EmoteID.TownNurse, DustID.GreenFairy, Flourish.Rise),
		[NPCID.ArmsDealer] = new("ArmsDealer", EmoteID.ItemMinishark, EmoteID.EmotionLove, EmoteID.TownArmsDealer, DustID.SilverCoin, Flourish.Burst),
		[NPCID.Demolitionist] = new("Demolitionist", EmoteID.ItemDynamite, EmoteID.EmoteLaugh, EmoteID.TownDemolitionist, DustID.Torch, Flourish.Burst),
		[NPCID.DD2Bartender] = new("Tavernkeep", EmoteID.ItemBeer, EmoteID.EmoteHappiness, EmoteID.TownBartender, DustID.Cloud, Flourish.Rise),
		[NPCID.DyeTrader] = new("DyeTrader", EmoteID.EmoteNote, EmoteID.EmoteFear, EmoteID.TownDyeTrader, DustID.RainbowTorch, Flourish.Orbit),
		[NPCID.Stylist] = new("Stylist", EmoteID.EmoteNote, EmoteID.EmoteWink, EmoteID.TownStylist, DustID.PinkTorch, Flourish.Burst),
		[NPCID.Angler] = new("Angler", EmoteID.ItemFishingRod, EmoteID.EmoteSilly, EmoteID.TownAngler, DustID.Water, Flourish.Toss),
		[NPCID.Pirate] = new("Pirate", EmoteID.CritterPirate, EmoteID.EmoteLaugh, EmoteID.TownPirate, DustID.GoldCoin, Flourish.Toss),
		[NPCID.GoblinTinkerer] = new("GoblinTinkerer", EmoteID.ItemCog, EmoteID.EmotionLove, EmoteID.TownGoblinTinkerer, DustID.MinecartSpark, Flourish.Burst),
		[NPCID.Mechanic] = new("Mechanic", EmoteID.ItemCog, EmoteID.EmotionLove, EmoteID.TownMechanic, DustID.Electric, Flourish.Burst),
		[NPCID.WitchDoctor] = new("WitchDoctor", EmoteID.CritterSpider, EmoteID.EmoteWink, EmoteID.TownWitchDoctor, DustID.GreenTorch, Flourish.Orbit),
		[NPCID.BestiaryGirl] = new("Zoologist", EmoteID.CritterBunny, EmoteID.EmoteHappiness, EmoteID.TownBestiaryGirl, DustID.PinkFairy, Flourish.Rise),
		[NPCID.Wizard] = new("Wizard", EmoteID.ItemManaPotion, EmoteID.EmoteConfused, EmoteID.TownWizard, DustID.BlueFairy, Flourish.Orbit),
		[NPCID.PartyGirl] = new("PartyGirl", EmoteID.PartyBalloons, EmoteID.PartyCake, EmoteID.TownPartyGirl, DustID.Confetti, Flourish.Fall),
		[NPCID.Clothier] = new("Clothier", EmoteID.BossSkeletron, EmoteID.EmoteHappiness, EmoteID.TownClothier, DustID.PurpleTorch, Flourish.Orbit),
		[NPCID.Truffle] = new("Truffle", EmoteID.EmoteSleep, EmoteID.EmoteHappiness, EmoteID.TownTruffle, DustID.GlowingMushroom, Flourish.Rise),
		[NPCID.TaxCollector] = new("TaxCollector", EmoteID.EmoteScowl, EmoteID.EmoteAnger, EmoteID.TownTaxCollector, DustID.CopperCoin, Flourish.Toss),
		[NPCID.SantaClaus] = new("SantaClaus", EmoteID.EventSnow, EmoteID.EmoteLaugh, EmoteID.TownSanta, DustID.Snow, Flourish.Fall),
		[NPCID.Steampunker] = new("Steampunker", EmoteID.WeatherCloudy, EmoteID.EmoteWink, EmoteID.TownSteampunker, DustID.Smoke, Flourish.Puff),
		[NPCID.Cyborg] = new("Cyborg", EmoteID.EmoteConfused, EmoteID.ItemCog, EmoteID.TownCyborg, DustID.Electric, Flourish.Burst),
		[NPCID.Princess] = new("Princess", EmoteID.EmotionLove, EmoteID.EmotionLove, EmoteID.TownPrincess, DustID.PinkFairy, Flourish.Orbit),
		[NPCID.TravellingMerchant] = new("TravellingMerchant", EmoteID.ItemDiamondRing, EmoteID.EmoteWink, EmoteID.TownTravellingMerchant, DustID.PlatinumCoin, Flourish.Toss),
		[NPCID.Dryad] = new("Dryad", EmoteID.MiscTree, EmoteID.EmoteScowl, EmoteID.TownDryad, DustID.GrassBlades, Flourish.Orbit),
		[NPCID.SkeletonMerchant] = new("SkeletonMerchant", EmoteID.EmoteNote, EmoteID.EmoteWink, EmoteID.TownSkeletonMerchant, DustID.Bone, Flourish.Toss),
		[NPCID.OldMan] = new("OldMan", EmoteID.EmoteFear, EmoteID.EmoteSadness, EmoteID.TownOldman, DustID.PurpleTorch, Flourish.Puff),
		[ModContent.NPCType<MoonPriestess>()] = new("Priestess", EmoteID.BossMoonmoon, EmoteID.EmoteHappiness, EmoteID.BossMoonmoon, DustID.WhiteTorch, Flourish.Orbit),
	};

	private static (int, int)[] Pairs() => [
		(NPCID.Guide, NPCID.Painter), (NPCID.Merchant, NPCID.Golfer), (NPCID.Nurse, NPCID.ArmsDealer),
		(NPCID.Demolitionist, NPCID.DD2Bartender), (NPCID.DyeTrader, NPCID.Stylist), (NPCID.Angler, NPCID.Pirate),
		(NPCID.GoblinTinkerer, NPCID.Mechanic), (NPCID.WitchDoctor, NPCID.BestiaryGirl), (NPCID.Wizard, NPCID.PartyGirl),
		(NPCID.Clothier, NPCID.Truffle), (NPCID.TaxCollector, NPCID.SantaClaus), (NPCID.Steampunker, NPCID.Cyborg),
		(NPCID.Princess, NPCID.TravellingMerchant), (NPCID.Dryad, ModContent.NPCType<MoonPriestess>()),
	];
}

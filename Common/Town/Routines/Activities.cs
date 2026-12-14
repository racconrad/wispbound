using System;
using System.Collections.Generic;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Town.Routines;

internal enum Place { Furniture, Bed, Sky, Water, Here, Home }
internal enum Hours { Any, Day, Night }

// Item: held while doing it (0 none). Dust: -1 none.
internal readonly record struct Activity(Place Where, Hours When, int Item, int Emote, int Dust, params int[] Tiles);

/// <summary>What a townsperson can do with their time, and who likes what.</summary>
internal static class Activities
{
	public const int Read = 0, Eat = 1, Drink = 2, Warm = 3, Cook = 4, Craft = 5, Garden = 6, Play = 7,
		Admire = 8, Sleep = 9, Stargaze = 10, Fish = 11, Stretch = 12, Hum = 13, Show = 14, GoHome = 15;

	public static readonly Activity[] All = [
		new(Place.Furniture, Hours.Any, ItemID.Book, EmoteID.EmoteHappiness, -1, TileID.Bookcases),
		new(Place.Furniture, Hours.Any, ItemID.BowlofSoup, EmoteID.ItemSoup, -1, TileID.Tables, TileID.Tables2),
		new(Place.Furniture, Hours.Any, ItemID.Ale, EmoteID.ItemBeer, -1, TileID.Kegs),
		new(Place.Furniture, Hours.Any, 0, EmoteID.MiscFire, DustID.Smoke, TileID.Fireplace, TileID.Campfire),
		new(Place.Furniture, Hours.Any, ItemID.CookedFish, EmoteID.ItemCookedFish, DustID.Smoke, TileID.CookingPots),
		new(Place.Furniture, Hours.Day, ItemID.IronHammer, EmoteID.ItemCog, DustID.MinecartSpark, TileID.Anvils, TileID.WorkBenches, TileID.TinkerersWorkbench),
		new(Place.Furniture, Hours.Day, ItemID.EmptyBucket, EmoteID.MiscTree, DustID.Water, TileID.ClayPot, TileID.PottedPlants1, TileID.PottedPlants2, TileID.PlanterBox),
		new(Place.Furniture, Hours.Any, 0, EmoteID.EmoteNote, -1, TileID.Pianos),
		new(Place.Furniture, Hours.Day, 0, EmoteID.EmoteHappiness, -1, TileID.Painting3X3, TileID.Painting4X3, TileID.Painting6X4, TileID.Painting2X3, TileID.Painting3X2, TileID.Statues),
		new(Place.Bed, Hours.Night, 0, EmoteID.EmoteSleep, -1, TileID.Beds),
		new(Place.Sky, Hours.Night, ItemID.Binoculars, EmoteID.BossMoonmoon, DustID.YellowStarDust),
		new(Place.Water, Hours.Day, ItemID.WoodFishingPole, EmoteID.ItemFishingRod, -1),
		new(Place.Here, Hours.Day, 0, EmoteID.EmoteRun, -1),
		new(Place.Here, Hours.Any, 0, EmoteID.EmoteNote, -1),
		new(Place.Here, Hours.Any, 0, -1, -1),
		new(Place.Home, Hours.Any, 0, EmoteID.EmoteHappiness, -1),
	];

	private static Dictionary<int, (int[] Likes, int Item, bool Owl)> people;

	// Owls stay up at night instead of going to bed.
	public static (int[] Likes, int Item, bool Owl) Of(int type) =>
		(people ??= Build()).TryGetValue(type, out var person) ? person : (Array.Empty<int>(), 0, false);

	private static Dictionary<int, (int[], int, bool)> Build() => new() {
		[NPCID.Guide] = ([Read, Craft], ItemID.Book, false),
		[NPCID.Painter] = ([Admire, Stargaze], ItemID.Paintbrush, false),
		[NPCID.Merchant] = ([Show, Eat], ItemID.PiggyBank, false),
		[NPCID.Golfer] = ([Stretch, Show], ItemID.GolfBall, false),
		[NPCID.Nurse] = ([Read, Cook], ItemID.HealingPotion, false),
		[NPCID.ArmsDealer] = ([Craft, Drink], ItemID.Minishark, false),
		[NPCID.Demolitionist] = ([Drink, Craft], ItemID.Bomb, false),
		[NPCID.DD2Bartender] = ([Drink, Cook], ItemID.Ale, true),
		[NPCID.DyeTrader] = ([Garden, Admire], ItemID.DyeVat, false),
		[NPCID.Stylist] = ([Admire, Hum], ItemID.StylistKilLaKillScissorsIWish, false),
		[NPCID.Angler] = ([Fish, Eat], ItemID.WoodFishingPole, false),
		[NPCID.Pirate] = ([Drink, Fish], ItemID.Cannonball, true),
		[NPCID.GoblinTinkerer] = ([Craft, Read], ItemID.IronHammer, false),
		[NPCID.Mechanic] = ([Craft, Stretch], ItemID.Wrench, false),
		[NPCID.WitchDoctor] = ([Garden, Warm], ItemID.Stinger, true),
		[NPCID.BestiaryGirl] = ([Garden, Stretch], ItemID.Bunny, true),
		[NPCID.Wizard] = ([Read, Stargaze], ItemID.SpellTome, true),
		[NPCID.PartyGirl] = ([Play, Stretch], ItemID.ConfettiCannon, true),
		[NPCID.Clothier] = ([Read, Warm], ItemID.Silk, false),
		[NPCID.Truffle] = ([Garden, Sleep], ItemID.GlowingMushroom, false),
		[NPCID.TaxCollector] = ([Show, Read], ItemID.GoldCoin, false),
		[NPCID.SantaClaus] = ([Warm, Eat], ItemID.Present, false),
		[NPCID.Steampunker] = ([Craft, Admire], ItemID.Cog, false),
		[NPCID.Cyborg] = ([Craft, Stargaze], ItemID.Nanites, true),
		[NPCID.Princess] = ([Play, Admire], ItemID.Diamond, false),
		[NPCID.TravellingMerchant] = ([Eat, Show], ItemID.GoldWatch, false),
		[NPCID.SkeletonMerchant] = ([Warm, Show], ItemID.Bone, true),
		[NPCID.Dryad] = ([Garden, Stargaze], ItemID.Acorn, true),
		[ModContent.NPCType<MoonPriestess>()] = ([Stargaze, Read], 0, true),
	};
}

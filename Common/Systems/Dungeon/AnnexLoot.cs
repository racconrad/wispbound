using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Content.Items;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>What each room keeps in its chest. Nothing here goes past what the dungeon already offers.</summary>
internal static class AnnexLoot
{
	private static int Mod<T>() where T : ModItem => ModContent.ItemType<T>();

	public static void Traps(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Gold, [
		(ItemID.DartTrap, 3, 6), (ItemID.GrayPressurePlate, 3, 6), (ItemID.Wire, 30, 60), (ItemID.Dynamite, 3, 8),
		(ItemID.TrapsightPotion, 2, 3), (ItemID.GoldCoin, 3, 6), (ItemID.ShoeSpikes, 1, 1)], [ItemID.GoldenKey]);

	public static void Greenhouse(int x, int floor) => StructureChest.Place(x, floor, StructureChest.LivingWood, [
		(Mod<SporeGland>(), 8, 14), (ItemID.HerbBag, 3, 5), (ItemID.DaybloomSeeds, 5, 10), (ItemID.BlinkrootSeeds, 5, 10),
		(ItemID.JungleSpores, 4, 8), (ItemID.GoldCoin, 2, 4), (ItemID.FlowerBoots, 1, 1)], [ItemID.AnkletoftheWind, ItemID.FeralClaws]);

	public static void Punishment(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Webbed, [
		(ItemID.Bone, 30, 60), (ItemID.Chain, 10, 20), (Mod<SpiritEssence>(), 6, 12), (ItemID.IronskinPotion, 2, 3),
		(ItemID.RagePotion, 1, 2), (ItemID.GoldCoin, 2, 5), (ItemID.CobaltShield, 1, 1)], [ItemID.ObsidianSkull, ItemID.Shackle]);

	public static void Library(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Gold, [
		(ItemID.Book, 4, 8), (Mod<SpiritEssence>(), 6, 12), (ItemID.ManaCrystal, 1, 2), (ItemID.ManaRegenerationPotion, 2, 3),
		(ItemID.MagicPowerPotion, 2, 3), (ItemID.GoldCoin, 3, 6), (ItemID.WaterBolt, 1, 1)]);

	public static void Chamber(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Gold, [
		(ItemID.LifeCrystal, 1, 2), (Mod<VeilShard>(), 6, 10), (ItemID.HealingPotion, 5, 10), (ItemID.GoldCoin, 8, 12), (ItemID.Muramasa, 1, 1)],
		[ItemID.Valor, ItemID.BlueMoon]);

	public static void Crypt(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Webbed, [
		(ItemID.Bone, 20, 40), (Mod<SpiritEssence>(), 5, 10), (ItemID.NightOwlPotion, 2, 4), (ItemID.ShinePotion, 2, 4),
		(ItemID.GoldCoin, 2, 5), (ItemID.ShadowKey, 1, 1)], [ItemID.GoldenKey]);

	public static void Laboratory(int x, int floor) => StructureChest.Place(x, floor, StructureChest.RichMahogany, [
		(ItemID.BottledWater, 10, 20), (ItemID.Daybloom, 5, 10), (Mod<PrismShard>(), 4, 8), (ItemID.RegenerationPotion, 2, 4),
		(ItemID.SwiftnessPotion, 2, 4), (ItemID.GoldCoin, 2, 4), (ItemID.MagicMissile, 1, 1)]);

	public static void Cistern(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Water, [
		(ItemID.GillsPotion, 2, 4), (ItemID.WaterWalkingPotion, 2, 4), (ItemID.Coral, 8, 14), (ItemID.GoldCoin, 3, 6), (ItemID.AquaScepter, 1, 1)],
		[ItemID.Flipper, ItemID.BreathingReed]);

	public static void Armory(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Gold, [
		(ItemID.SilverBar, 8, 14), (ItemID.GoldBar, 6, 10), (ItemID.JestersArrow, 40, 80), (ItemID.EndurancePotion, 2, 3),
		(ItemID.GoldCoin, 2, 5), (ItemID.Handgun, 1, 1)]);

	public static void Chapel(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Pearlwood, [
		(ItemID.LifeCrystal, 1, 2), (ItemID.LifeforcePotion, 2, 3), (Mod<SpiritEssence>(), 5, 10), (ItemID.GoldCoin, 2, 5), (ItemID.BandofRegeneration, 1, 1)],
		[ItemID.BandofStarpower]);

	public static void Treasury(int x, int floor) => StructureChest.Place(x, floor, StructureChest.Gold, [
		(ItemID.GoldCoin, 12, 20), (ItemID.Diamond, 3, 6), (ItemID.Ruby, 4, 8), (Mod<PrismShard>(), 5, 9),
		(ItemID.SpelunkerPotion, 2, 4), (ItemID.LuckyCoin, 1, 1)], [ItemID.GoldenKey]);
}

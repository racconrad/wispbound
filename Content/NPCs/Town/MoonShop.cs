using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;
using Wispbound.Common.Systems;
using Wispbound.Content.Items.Moon;

namespace Wispbound.Content.NPCs.Town;

// What the priestess sells for lunar tributes, ordered by how far the world has come.
internal static class MoonShop
{
	// Wares sold several at a time: the shop hands over one, the rest follow (MoonPurchases).
	internal static readonly Dictionary<int, int> Bundles = new() {
		[ItemID.SoulofLight] = 5, [ItemID.SoulofNight] = 5, [ItemID.SoulofFlight] = 5,
		[ItemID.PixieDust] = 10, [ItemID.CrystalShard] = 10, [ItemID.Ectoplasm] = 5
	};

	internal static void Fill(Mod mod, NPCShop shop) {
		void Sell(int type, int price, params Condition[] conditions) {
			if (ShelvedBosses.Summon(type)) return;
			var item = new Item(type) { shopCustomPrice = price, shopSpecialCurrency = LunarCurrency.Id };
			if (Bundles.TryGetValue(type, out int count)) item.stack = count;
			shop.Add(item, conditions);
		}
		void Ours<T>(int price, params Condition[] conditions) where T : ModItem => Sell(ModContent.ItemType<T>(), price, conditions);
		int Named(string name) => mod.Find<ModItem>(name).Type;

		Sell(ItemID.GreaterHealingPotion, 2);
		Sell(ItemID.GreaterManaPotion, 1);
		Sell(ItemID.LifeforcePotion, 6);
		Sell(ItemID.SoulofLight, 3);
		Sell(ItemID.SoulofNight, 3);
		Sell(ItemID.PixieDust, 2);
		Sell(ItemID.CrystalShard, 2);
		Sell(ItemID.FrostCore, 30, Condition.InSnow);
		Sell(ItemID.AncientBattleArmorMaterial, 30, Condition.InDesert);
		Sell(ItemID.GiantHarpyFeather, 60, Condition.MoonPhaseFull);
		Sell(ItemID.MoonCharm, 20);
		Sell(ItemID.HandWarmer, 20);
		Sell(Named("LunarShard"), 8);
		Sell(Named("BloodMoonShard"), 8);

		Ours<MoonCrescentBlade>(60);
		Ours<MoonBow>(60);
		Ours<MoonTome>(60);
		Ours<MoonOwlStaff>(60);
		Ours<MoonMirror>(120, NotOwned<MoonMirror>());

		Ours<LunarChallenge>(5);
		Sell(ItemID.BloodMoonStarter, 10);
		Ours<BlueMoonLantern>(15);
		Ours<StarNightChime>(10);
		Sell(ModContent.ItemType<CrackedMineLamp>(), 6, Condition.DownedSkeletron);
		Sell(ModContent.ItemType<ClosedEyeAmulet>(), 10);
		Sell(ModContent.ItemType<DrownedConch>(), 12);
		Sell(ModContent.ItemType<NeedleEgg>(), 14, Condition.DownedMechBossAll);
		Sell(ModContent.ItemType<YagaMortar>(), 14, Condition.DownedMechBossAll);
		Sell(ModContent.ItemType<GorynychHorn>(), 18, Condition.DownedPlantera);

		Sell(ItemID.HallowedBar, 3, Condition.DownedMechBossAny);
		Sell(ItemID.LifeFruit, 15, Condition.DownedMechBossAny);
		Sell(ItemID.TurtleShell, 40, Condition.DownedMechBossAny);
		Sell(ItemID.SoulofFlight, 5, Condition.DownedMechBossAny);
		Sell(ItemID.MoonShell, 30, Condition.DownedMechBossAll);
		Sell(Named("EclipseShard"), 10, Condition.DownedMechBossAll);

		Sell(ItemID.Ectoplasm, 12, Condition.DownedPlantera);
		Sell(ItemID.LihzahrdPowerCell, 20, Condition.Hardmode);
		Sell(ItemID.PumpkinMoonMedallion, 40, Condition.DownedPlantera);
		Sell(ItemID.NaughtyPresent, 40, Condition.DownedPlantera);

		Sell(ItemID.SunStone, 30, Condition.DownedGolem);
		Sell(ItemID.RodofDiscord, 450, Condition.DownedGolem);
		Sell(ItemID.BrokenHeroSword, 80, Condition.DownedGolem);
		Ours<TributeLantern>(80, Condition.DownedGolem, NotOwned<TributeLantern>(), Unused(p => p.Lantern));

		Ours<TideSeal>(100, Condition.DownedEmpressOfLight, NotOwned<TideSeal>(), Unused(p => p.Seal));
	}

	private static Condition NotOwned<T>() where T : ModItem =>
		new("Mods.Wispbound.Moon.NotOwned", () => !Main.LocalPlayer.HasItem(ModContent.ItemType<T>()));

	private static Condition Unused(System.Func<MoonPurchases, bool> taken) =>
		new("Mods.Wispbound.Moon.NotOwned", () => !taken(Main.LocalPlayer.GetModPlayer<MoonPurchases>()));
}

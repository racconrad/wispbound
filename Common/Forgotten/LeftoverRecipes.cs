using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Fae.Unseelie;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Items.Sky;

namespace Wispbound.Common.Forgotten;

// More to make with the materials that had one use or had lost theirs with the unfinished weapons.
public class LeftoverRecipes : ModSystem
{
	private static Condition enabled;

	public override void AddRecipes() {
		enabled = new Condition(Language.GetText("Mods.Wispbound.Extras.RecipeCondition"), () => WispboundWorldConfig.Now.LeftoverRecipes);

		Make<StormCore>(ItemID.ShinyRedBalloon, 1, ItemID.Feather, 5);
		Make<StormCore>(ItemID.LuckyHorseshoe, 1, ItemID.GoldBar, 8);
		Make<StormCore>(ItemID.AnkletoftheWind, 1, ItemID.Feather, 8);
		Make<CrystalCore>(ItemID.BandofStarpower, 1, ItemID.FallenStar, 5);
		Make<CrystalCore>(ItemID.ManaCrystal, 3, ItemID.FallenStar, 3);
		Make<CrystalCore>(ItemID.SpelunkerPotion, 6, ItemID.BottledWater, 6);
		Make<WillOWispCore>(ItemID.MagicLantern, 1, ItemID.Gel, 30);
		Make<WillOWispCore>(ItemID.ShinePotion, 8, ItemID.BottledWater, 8);
		Make<WillOWispCore>(ItemID.NightOwlPotion, 8, ItemID.BottledWater, 8);

		Make<FaeDust>(ItemID.FeatherfallPotion, 2, ItemID.BottledWater, 2, 3);
		Make<FaeDust>(ItemID.SwiftnessPotion, 3, ItemID.BottledWater, 3, 3);
		Make<VeilShard>(ItemID.InvisibilityPotion, 3, ItemID.BottledWater, 3, 2);
		Make<VoidEssence>(ItemID.WormholePotion, 5, ItemID.BottledWater, 5, 1);
		Make<VoidEssence>(ItemID.ObsidianSkinPotion, 3, ItemID.BottledWater, 3, 2);
		Make<ChoralPlume>(ItemID.CreativeWings, 1, ItemID.Feather, 10, 6);
		Make<ChoralPlume>(ItemID.FeatherfallPotion, 4, ItemID.BottledWater, 4, 2);
		Make<SporeGland>(ItemID.GlowingMushroom, 20, ItemID.MudBlock, 5, 1);
		Make<StormShard>(ItemID.Cloud, 25, ItemID.Glass, 5, 1);
		Make<SpiritEssence>(ItemID.RecallPotion, 3, ItemID.BottledWater, 3, 2);
		Make<WispCore>(ItemID.LifeforcePotion, 4, ItemID.BottledWater, 4, 2);
	}

	private static void Make<T>(int result, int amount, int other, int count, int cores = 1) where T : ModItem =>
		Recipe.Create(result, amount).AddIngredient<T>(cores).AddIngredient(other, count).AddTile(TileID.Anvils)
			.AddCondition(enabled).Register();
}

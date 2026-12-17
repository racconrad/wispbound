using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Gems;
using Wispbound.Content.Tiles.Cave;

namespace Wispbound.Content.Items.Materials.Gems;

public class ElementalGemOre : ModItem
{
	public override void SetStaticDefaults() {
		Item.ResearchUnlockCount = 100;
		ItemID.Sets.ExtractinatorMode[Type] = Type;
	}

	public override void SetDefaults() {
		Item.DefaultToPlaceableTile(ModContent.TileType<ElementalGemVeinTile>());
		Item.width = 24;
		Item.height = 24;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(silver: 4);
	}

	public override void ExtractinatorUse(int extractinatorBlockType, ref int resultType, ref int resultStack) {
		resultType = GemTraits.ItemOf(Main.rand.Next(GemTraits.Count));
		resultStack = 1;
	}

	public override void AddRecipes() {
		for (int gem = 0; gem < GemTraits.Count; gem++) {
			Recipe.Create(GemTraits.ItemOf(gem))
				.AddIngredient(this, 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}

public class PrismaticCrystal : ModItem
{
	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

	public override void SetDefaults() {
		Item.width = 24;
		Item.height = 24;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(silver: 25);
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient<ElementalGemOre>(4)
		.AddRecipeGroup(GemRecipeGroup.Key)
		.AddTile(TileID.Furnaces)
		.Register();
}

public class GemRecipeGroup : ModSystem
{
	public const string Key = "Wispbound:AnyGem";

	public override void AddRecipeGroups() {
		int[] gems = new int[GemTraits.Count];
		for (int i = 0; i < GemTraits.Count; i++) gems[i] = GemTraits.ItemOf(i);
		RecipeGroup.RegisterGroup(Key, new RecipeGroup(() => "Any Gem", gems));
	}
}

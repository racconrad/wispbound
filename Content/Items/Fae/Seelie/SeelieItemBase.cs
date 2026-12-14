using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Fae.Seelie;
using Wispbound.Content.Tiles.Fae.Lanterns;

namespace Wispbound.Content.Items.Fae.Seelie;

public abstract class SeelieCritterItemBase : ModItem
{
	protected abstract SeelieKind Kind { get; }
	protected abstract int NpcType { get; }

	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 5;

	public override void SetDefaults() {
		SeelieSpec spec = SeelieCatalog.Get(Kind);
		Item.useStyle = ItemUseStyleID.Swing;
		Item.autoReuse = true;
		Item.useTurn = true;
		Item.useAnimation = 15;
		Item.useTime = 10;
		Item.maxStack = Item.CommonMaxStack;
		Item.consumable = true;
		Item.noUseGraphic = true;
		Item.width = 24;
		Item.height = 24;
		Item.makeNPC = NpcType;
		Item.bait = spec.BaitPower;
		Item.rare = spec.Rarity;
		Item.value = Item.sellPrice(silver: 10 + spec.BaitPower / 2);
	}
}

public abstract class FaeLanternItemBase : ModItem
{
	protected abstract SeelieKind Kind { get; }
	protected abstract int CritterItemType { get; }

	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

	public override void SetDefaults() {
		SeelieSpec spec = SeelieCatalog.Get(Kind);
		Item.DefaultToPlaceableTile(ModContent.TileType<FaeLanternTile>(), (int)Kind);
		Item.width = 20;
		Item.height = 32;
		Item.rare = spec.Rarity;
		Item.value = Item.sellPrice(silver: 25);
	}

	public override void AddRecipes() {
		Recipe r = CreateRecipe()
			.AddIngredient(CritterItemType)
			.AddIngredient(ItemID.Glass, 2)
			.AddRecipeGroup(RecipeGroupID.IronBar, 2)
			.AddTile(TileID.WorkBenches);
		if (ModContent.TryFind("Wispbound", "FaeDust", out ModItem dust))
			r.AddIngredient(dust.Type, 2);
		r.Register();
	}
}

public abstract class FaeJarItemBase : ModItem
{
	protected abstract SeelieKind Kind { get; }
	protected abstract int CritterItemType { get; }

	public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

	public override void SetDefaults() {
		SeelieSpec spec = SeelieCatalog.Get(Kind);
		Item.DefaultToPlaceableTile(ModContent.TileType<FaeJarTile>(), (int)Kind);
		Item.width = 20;
		Item.height = 24;
		Item.rare = spec.Rarity;
		Item.value = Item.sellPrice(silver: 18);
	}

	public override void AddRecipes() =>
		CreateRecipe()
			.AddIngredient(CritterItemType)
			.AddIngredient(ItemID.Bottle)
			.Register();
}

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Consumables;
using Wispbound.Content.Items.Consumables.Tonics;
using Wispbound.Content.Items.Placeable;

namespace Wispbound.Common.Systems
{
	public class MaterialRecipes : ModSystem
	{
		internal const string EvilChunk = "Wispbound:EvilChunk";

		public override void AddRecipeGroups() {
			RecipeGroup.RegisterGroup(EvilChunk, new RecipeGroup(
				() => Language.GetTextValue("Mods.Wispbound.RecipeGroups.EvilChunk"),
				ItemID.RottenChunk, ItemID.Vertebrae));
		}

		public override void AddRecipes() {
			Recipe.Create(ModContent.ItemType<PrismShard>(), 2)
				.AddIngredient(ItemID.Amethyst, 3).AddIngredient(ItemID.AntlionMandible).AddTile(TileID.Furnaces).Register();

			Recipe.Create(ItemID.Diamond).AddIngredient<PrismShard>(4).AddTile(TileID.Anvils).Register();
			Recipe.Create(ItemID.Sapphire).AddIngredient<StormShard>(4).AddTile(TileID.Anvils).Register();
			Recipe.Create(ItemID.Emerald).AddIngredient<SporeGland>(4).AddTile(TileID.Anvils).Register();
			Recipe.Create(ItemID.FallenStar).AddIngredient<SpiritEssence>(3).AddTile(TileID.DemonAltar).Register();

			Recipe.Create(ItemID.SharkToothNecklace)
				.AddIngredient<SporeGland>(6).AddIngredient(ItemID.SharkFin, 2).AddIngredient(ItemID.Chain)
				.AddTile(TileID.TinkerersWorkbench).Register();
			Recipe.Create(ItemID.CloudinaBottle)
				.AddIngredient<StormShard>(5).AddIngredient(ItemID.Feather, 3).AddIngredient(ItemID.Bottle)
				.AddTile(TileID.Anvils).Register();
			Recipe.Create(ItemID.SpelunkerPotion, 2)
				.AddIngredient<VoidEssence>(2).AddIngredient(ItemID.BlackLens).AddIngredient(ItemID.BottledWater)
				.AddTile(TileID.Bottles).Register();

			Recipe.Create(ModContent.ItemType<FaeSlippers>())
				.AddIngredient(ItemID.OldShoe).AddIngredient<SpiritEssence>(8).AddIngredient(ItemID.Feather, 2)
				.AddTile(TileID.Anvils).Register();
			Recipe.Create(ModContent.ItemType<SpiritSightPotion>())
				.AddIngredient(ItemID.Lens, 2).AddIngredient<SpiritEssence>().AddIngredient(ItemID.BottledWater)
				.AddTile(TileID.Bottles).Register();
			Recipe.Create(ItemID.Silk, 20)
				.AddIngredient(ItemID.TatteredCloth, 3).AddIngredient(ItemID.Cobweb, 20).AddIngredient<VeilShard>(5)
				.AddTile(TileID.Loom).Register();
			Recipe.Create(ItemID.Wire, 50)
				.AddIngredient(ItemID.TinCan, 2).AddIngredient(ItemID.Glass, 10).AddTile(TileID.Anvils).Register();
			Recipe.Create(ItemID.LesserManaPotion, 3)
				.AddIngredient(ItemID.GlowingMushroom, 5).AddIngredient<SpiritEssence>().AddTile(TileID.Bottles).Register();
			Recipe.Create(ModContent.ItemType<ShardTonic>())
				.AddIngredient(ItemID.Amber, 2).AddIngredient<PrismShard>(3).AddTile(TileID.Bottles).Register();

			Recipe.Create(ItemID.ShoeSpikes)
				.AddIngredient(ItemID.OldShoe).AddIngredient(ItemID.Chain).AddRecipeGroup(RecipeGroupID.IronBar, 3)
				.AddTile(TileID.Anvils).Register();
			Recipe.Create(ItemID.EmptyBucket).AddIngredient(ItemID.TinCan, 3).AddTile(TileID.Anvils).Register();
			Recipe.Create(ItemID.GillsPotion)
				.AddIngredient(ItemID.FishingSeaweed).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.BottledWater)
				.AddTile(TileID.Bottles).Register();
		}
	}
}

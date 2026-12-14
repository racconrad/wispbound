using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Accessories;

namespace Wispbound.Common.Systems
{
	public class CrossRecipes : ModSystem
	{
		public override void AddRecipes() {
			Recipe.Create(ModContent.ItemType<VoidFocus>())
				.AddIngredient(ItemID.ShadowScale, 8)
				.AddIngredient(ItemID.FallenStar, 5)
				.AddIngredient<SpiritEssence>(4)
				.AddTile(TileID.DemonAltar)
				.Register();

			Recipe.Create(ModContent.ItemType<VoidFocus>())
				.AddIngredient(ItemID.TissueSample, 8)
				.AddIngredient(ItemID.FallenStar, 5)
				.AddIngredient<SpiritEssence>(4)
				.AddTile(TileID.DemonAltar)
				.Register();

			Recipe.Create(ModContent.ItemType<ChaosDice>())
				.AddIngredient<SporeGland>(6)
				.AddIngredient<PrismShard>(6)
				.AddIngredient<StormShard>(6)
				.AddIngredient<VoidEssence>(6)
				.AddIngredient<WispCore>()
				.AddTile(TileID.Anvils)
				.Register();

			Recipe.Create(ModContent.ItemType<ResonancePrism>())
				.AddIngredient<PrismShard>(12)
				.AddIngredient<StormShard>(8)
				.AddIngredient<SpiritEssence>(8)
				.AddIngredient<WispiteBar>(5)
				.AddTile(TileID.Anvils)
				.Register();

			Recipe.Create(ModContent.ItemType<EchoCore>())
				.AddIngredient<VoidEssence>(14)
				.AddIngredient<SporeGland>(8)
				.AddIngredient<SpiritEssence>(10)
				.AddTile(TileID.Anvils)
				.Register();

			Recipe.Create(ModContent.ItemType<PrismaticCatalyst>())
				.AddIngredient<ResonancePrism>()
				.AddIngredient<EchoCore>()
				.AddIngredient(ItemID.SoulofLight, 6)
				.AddIngredient(ItemID.SoulofNight, 6)
				.AddIngredient(ItemID.CrystalShard, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}

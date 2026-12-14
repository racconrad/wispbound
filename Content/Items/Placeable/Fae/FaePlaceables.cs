using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Items.Placeable.Fae
{
	public class FaeCrystalCluster : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<FaeCrystalClusterTile>());
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 2);
		}
	}

	public class FaeCrystalClusterSmall : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<FaeCrystalClusterSmallTile>());
			Item.width = 20;
			Item.height = 24;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 1);
		}
	}

	public class LanternCap : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<LanternCapTile>());
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 2);
		}
	}

	public class BlightBloom : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<BlightBloomTile>());
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 2);
		}
	}

	public class FairyRing : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 5;

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<FairyRingTile>());
			Item.width = 28;
			Item.height = 18;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 25);
		}
	}

	public class FaeChest : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<FaeChestTile>());
			Item.width = 28;
			Item.height = 24;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 10);
		}
	}
}

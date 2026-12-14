using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items
{
	public class PrismShard : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

		public override void SetDefaults() {
			Item.width = 14;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 3);
			Item.rare = ItemRarityID.Blue;
		}
	}
}

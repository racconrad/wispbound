using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items
{
	public class WispCore : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 20);
			Item.rare = ItemRarityID.Green;
		}
	}
}

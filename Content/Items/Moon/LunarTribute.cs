using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Moon;

// The moon's coin: offered to the priestess to bless weapons and to buy from her.
public class LunarTribute : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 48;
		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.LightPurple;
		Item.value = Item.sellPrice(silver: 20);
	}
}

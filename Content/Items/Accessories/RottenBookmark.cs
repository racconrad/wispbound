using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories;

public class RottenBookmark : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToAccessory(38, 38);
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(gold: 2);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<BookmarkPlayer>().rotten = true;
}

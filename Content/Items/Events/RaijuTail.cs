using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Events;

public class RaijuTail : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToAccessory(28, 28);
		Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 2));
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.noFallDmg = true;
		player.moveSpeed += 0.10f;
		player.GetModPlayer<EventAccessoryPlayer>().RaijuTail = true;
	}
}

using System;
using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Events;

public class HuntSpur : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToAccessory(28, 28);
		Item.SetShopValues(ItemRarityColor.Pink5, Item.sellPrice(gold: 5));
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.accRunSpeed = Math.Max(player.accRunSpeed, 6.75f);
		player.moveSpeed += 0.08f;
		player.GetModPlayer<EventAccessoryPlayer>().HuntSpur = true;
	}
}

using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Events;

public class FernFlower : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToAccessory(28, 28);
		Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 2));
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.findTreasure = true;
		player.GetModPlayer<EventAccessoryPlayer>().FernFlower = true;
		if (!hideVisual)
			Lighting.AddLight(player.Center, 0.7f, 0.35f, 0.45f);
	}
}

public class FernFlowerPickup : GlobalItem
{
	public override bool OnPickup(Item item, Player player) {
		if (item.type is Terraria.ID.ItemID.Heart or Terraria.ID.ItemID.CandyApple or Terraria.ID.ItemID.CandyCane
			or Terraria.ID.ItemID.Star or Terraria.ID.ItemID.SoulCake or Terraria.ID.ItemID.SugarPlum)
			player.GetModPlayer<EventAccessoryPlayer>().TriggerFernBloom();
		return true;
	}
}

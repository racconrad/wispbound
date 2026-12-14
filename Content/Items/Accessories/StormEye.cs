using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Accessories;

public class StormEye : ModItem
{
	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.accessory = true;
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 4);
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.GetCritChance(DamageClass.Ranged) += 10f;
		player.GetDamage(DamageClass.Ranged) += 0.08f;
	}
}

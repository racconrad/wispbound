using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Desert;

namespace Wispbound.Content.Items.Events;

public class NoonKerchief : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToAccessory(28, 28);
		Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 2));
	}

	public override void UpdateAccessory(Player player, bool hideVisual) {
		player.buffImmune[BuffID.Confused] = true;
		player.GetDamage(DamageClass.Generic) += 0.08f * DesertSun.NoonFactor();
		player.GetModPlayer<EventAccessoryPlayer>().NoonKerchief = true;
	}
}

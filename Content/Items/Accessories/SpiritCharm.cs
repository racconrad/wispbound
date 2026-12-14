using Terraria;
using Terraria.Enums;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories
{
	public class SpiritCharm : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(26, 26);
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 2));
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.statManaMax2 += 40;
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetModPlayer<SpiritCharmPlayer>().CharmEquipped = true;
		}
	}
}

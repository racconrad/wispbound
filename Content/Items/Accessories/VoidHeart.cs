using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories
{
	public class VoidHeart : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 2);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.statLifeMax2 += 20;
			player.GetModPlayer<ResonancePlayer>().voidHeartEquipped = true;
		}
	}
}

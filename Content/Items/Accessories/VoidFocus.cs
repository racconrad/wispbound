using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories
{
	public class VoidFocus : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(28, 28);
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<ResonancePlayer>().voidFocusEquipped = true;
		}
	}
}

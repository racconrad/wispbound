using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.Items.Sky
{
	public class TwinChoirCharm : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 30;
			Item.accessory = true;
			Item.expert = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<IriyPlayer>().TwinChoirCharm = true;
		}
	}
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.Items.Sky
{
	public class DownfeatherCloak : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.slowFall = true;
			player.noFallDmg = true;
			player.GetModPlayer<IriyPlayer>().DownfeatherCloak = true;
		}
	}
}

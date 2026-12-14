using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.Items.Sky
{
	public class StaticTuningFork : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 1, silver: 75);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<IriyPlayer>().StaticTuningFork = true;
		}
	}
}

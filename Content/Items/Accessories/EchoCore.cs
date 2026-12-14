using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories
{
	public class EchoCore : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(28, 28);
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			ResonancePlayer resonance = player.GetModPlayer<ResonancePlayer>();
			resonance.echoCoreEquipped = true;
			resonance.echoChance += 0.25f;
		}
	}
}

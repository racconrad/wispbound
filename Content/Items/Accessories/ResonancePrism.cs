using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories
{
	public class ResonancePrism : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(28, 32);
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			ResonancePlayer resonance = player.GetModPlayer<ResonancePlayer>();
			resonance.resonancePrismEquipped = true;
			resonance.reactionDamageMult += 0.15f;
		}
	}
}

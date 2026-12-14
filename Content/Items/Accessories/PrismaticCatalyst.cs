using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Items.Accessories
{
	public class PrismaticCatalyst : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToAccessory(28, 28);
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 6);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			ResonancePlayer resonance = player.GetModPlayer<ResonancePlayer>();
			resonance.prismaticCatalystEquipped = true;
			resonance.reactionDamageMult += 0.25f;
			resonance.echoChance += 0.25f;
		}
	}
}

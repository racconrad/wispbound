using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Mounts;

namespace Wispbound.Content.Items.Moon;

public class OracleBookKey : ModItem
{
	public override void SetDefaults() {
		Item.width = 38;
		Item.height = 38;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = 20;
		Item.useAnimation = 20;
		Item.noMelee = true;
		Item.UseSound = SoundID.Item79;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(gold: 2);
		Item.mountType = ModContent.MountType<OracleBook>();
	}
}

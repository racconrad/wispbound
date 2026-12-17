using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Secrets;
using Wispbound.Content.Projectiles.Secrets;

namespace Wispbound.Content.Items.Secrets;

public class MoonPebble : ModItem
{
	public override void SetDefaults() {
		Item.value = Item.sellPrice(gold: 1);
		Item.DefaultToVanitypet(ModContent.ProjectileType<LittleMoon>(), ModContent.BuffType<LittleMoonBuff>());
		(Item.width, Item.height) = (34, 36);
		Item.rare = ItemRarityID.Orange;
	}

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) player.AddBuff(Item.buffType, 3600);
		return true;
	}
}

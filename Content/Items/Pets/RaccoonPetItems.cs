using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Pets;
using Wispbound.Content.Projectiles.Pets;

namespace Wispbound.Content.Items.Pets;

public class RaccoonPetItem : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToVanitypet(ModContent.ProjectileType<RaccoonPet>(), ModContent.BuffType<RaccoonPetBuff>());
		(Item.width, Item.height) = (56, 58);
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.buyPrice(gold: 5);
	}

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) player.AddBuff(Item.buffType, 3600);
		return true;
	}
}

// Only from the shimmer, by way of a raccoon plush.
public class PrismaticRaccoonItem : ModItem
{
	public override void SetDefaults() {
		Item.DefaultToVanitypet(ModContent.ProjectileType<PrismaticRaccoonPet>(), ModContent.BuffType<PrismaticRaccoonBuff>());
		(Item.width, Item.height) = (56, 58);
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override bool? UseItem(Player player) {
		if (player.whoAmI == Main.myPlayer) player.AddBuff(Item.buffType, 3600);
		return true;
	}
}

public class ZoologistRaccoon : GlobalNPC
{
	public override void ModifyShop(NPCShop shop) {
		if (shop.NpcType == NPCID.BestiaryGirl) shop.Add(ModContent.ItemType<RaccoonPetItem>());
	}
}

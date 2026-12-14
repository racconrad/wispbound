using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Armor.Wispite
{
	[AutoloadEquip(EquipType.Head)]
	public class WispiteHelmet : ModItem
	{
		public override void SetStaticDefaults() => ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;

		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 28;
			Item.defense = 6;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(silver: 90);
		}

		public override void UpdateEquip(Player player) => player.GetCritChance(DamageClass.Melee) += 7f;

		public override bool IsArmorSet(Item head, Item body, Item legs) =>
			head.type == Type && body.type == ModContent.ItemType<WispiteBreastplate>()
				&& legs.type == ModContent.ItemType<WispiteGreaves>();

		public override void UpdateArmorSet(Player player) {
			player.setBonus = this.GetLocalizedValue("SetBonus");
			player.GetDamage(DamageClass.Melee) += 0.10f;
			player.GetModPlayer<WispiteSetPlayer>().SetEquipped = true;
		}

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(6).AddIngredient(ItemID.MeteoriteBar, 8).AddTile(TileID.Anvils).Register();
	}
}

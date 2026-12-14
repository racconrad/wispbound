using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Armor.Wispite
{
	[AutoloadEquip(EquipType.Legs)]
	public class WispiteGreaves : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 18;
			Item.defense = 7;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void UpdateEquip(Player player) => player.GetAttackSpeed(DamageClass.Melee) += 0.10f;

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(7).AddIngredient(ItemID.MeteoriteBar, 10).AddTile(TileID.Anvils).Register();
	}
}

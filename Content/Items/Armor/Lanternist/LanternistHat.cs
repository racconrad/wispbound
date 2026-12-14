using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Armor.Lanternist
{
	[AutoloadEquip(EquipType.Head)]
	public class LanternistHat : ModItem
	{
		public override void SetStaticDefaults() => ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;

		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 22;
			Item.defense = 5;
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(silver: 70));
		}

		public override void UpdateEquip(Player player) => player.GetDamage(DamageClass.Generic) += 0.06f;

		public override bool IsArmorSet(Item head, Item body, Item legs) =>
			head.type == Type && body.type == ModContent.ItemType<LanternistCoat>()
				&& legs.type == ModContent.ItemType<LanternistBoots>();

		public override void ArmorSetShadows(Player player) => player.armorEffectDrawShadowSubtle = true;

		public override void UpdateArmorSet(Player player) {
			player.setBonus = this.GetLocalizedValue("SetBonus");
			player.GetModPlayer<LanternistSetPlayer>().SetEquipped = true;
			Lighting.AddLight(player.Center, new Vector3(0.35f, 0.75f, 0.85f));
		}

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<SpiritEssence>(8).AddIngredient<WispCore>(4).AddTile(TileID.Anvils).Register();
	}
}

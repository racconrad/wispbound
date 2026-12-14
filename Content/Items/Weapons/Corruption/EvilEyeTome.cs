using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Corruption;

namespace Wispbound.Content.Items.Weapons.Corruption;

public class EvilEyeTome : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 30;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 22;
		Item.knockBack = 3f;
		Item.mana = 9;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item8;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<EvilEyeOrb>();
		Item.shootSpeed = 10f;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.ShadowScale, 8).AddTile(TileID.Anvils).Register();
}

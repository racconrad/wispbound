using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Jungle;

namespace Wispbound.Content.Items.Weapons.Jungle;

public class KodamaRattle : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = Item.height = 36;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 20;
		Item.knockBack = 3f;
		Item.mana = 8;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item35 with { Pitch = 0.5f };
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<KodamaRattleHead>();
		Item.shootSpeed = 9.5f;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.JungleSpores, 14).AddTile(TileID.Anvils).Register();
}

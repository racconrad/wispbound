using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Mire;

namespace Wispbound.Content.Items.Weapons.Mire;

public class ReedBlowpipe : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetStaticDefaults() => ItemID.Sets.DropSeedsIfInInventory[Type] = true;

	public override void SetDefaults() {
		Item.width = 44;
		Item.height = 18;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 26;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 38;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item63;
		Item.noMelee = Item.autoReuse = true;
		Item.useAmmo = AmmoID.Dart;
		Item.shoot = ModContent.ProjectileType<ReedDart>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position,
		ref Vector2 velocity, ref int type, ref int damage, ref float knockback) => type = Item.shoot;

	public override void AddRecipes() {
		foreach (int material in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
			CreateRecipe().AddIngredient<SporeGland>(12)
				.AddIngredient(material, 4).AddTile(TileID.Anvils).Register();
		}
	}
}

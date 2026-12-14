using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Snow;

namespace Wispbound.Content.Items.Weapons.Snow;

public class IcicleSling : ModItem, IMarkSource
{
	private const int CeilingRange = 30;
	private const int OpenSkyHeight = 20;
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = 30;
		Item.height = 34;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 21;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 28;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item1;
		Item.noMelee = Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<IcicleDrop>();
		Item.shootSpeed = 1f;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 40);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI)
			Projectile.NewProjectile(source, FormingPoint(Main.MouseWorld), Vector2.Zero, type, damage, knockback, player.whoAmI);
		return false;
	}

	// Just under the first ceiling above the cursor; a cursor inside the ground first climbs out of it.
	private static Vector2 FormingPoint(Vector2 cursor) {
		Point tile = cursor.ToTileCoordinates();
		bool inAir = false;
		for (int up = 0; up <= CeilingRange; up++) {
			int y = tile.Y - up;
			bool solid = WorldGen.InWorld(tile.X, y) && WorldGen.SolidTile(tile.X, y);
			if (solid && inAir)
				return new Vector2(cursor.X, (y + 1) * 16 + 15);
			inAir |= !solid;
		}
		return cursor - new Vector2(0f, OpenSkyHeight * 16);
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.IceBlock, 45).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
}

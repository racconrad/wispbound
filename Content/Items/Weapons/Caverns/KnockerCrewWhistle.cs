using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Caverns;
using Wispbound.Content.Projectiles.Caverns;

namespace Wispbound.Content.Items.Weapons.Caverns;

public class KnockerCrewWhistle : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = 48;
		Item.height = 34;
		Item.damage = 11;
		Item.DamageType = DamageClass.Summon;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.useTime = Item.useAnimation = 34;
		Item.noMelee = true;
		Item.mana = 10;
		Item.knockBack = 1.5f;
		Item.UseSound = SoundID.Item44;
		Item.buffType = ModContent.BuffType<KnockerCrewBuff>();
		Item.shoot = ModContent.ProjectileType<KnockerCrewMiner>();
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (player.whoAmI == Main.myPlayer) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectileDirect(source, player.Center, Vector2.Zero, type, damage,
				knockback, player.whoAmI).originalDamage = Item.damage;
		}
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<SpiritEssence>(8)
		.AddRecipeGroup(RecipeGroupID.IronBar, 5).AddTile(TileID.Anvils).Register();
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Forest;

namespace Wispbound.Content.Items.Weapons.Forest;

public class DecoyBow : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.DefaultToBow(27, 7f, false);
		Item.width = 24;
		Item.height = 46;
		Item.damage = 15;
		Item.knockBack = 1.5f;
		Item.UseSound = SoundID.Item5;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 65);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (player.whoAmI != Main.myPlayer) return false;
		var state = player.GetModPlayer<DecoyBowPlayer>();
		if (++state.Shots == 3) {
			state.Shots = 0;
			Vector2 aim = velocity.SafeNormalize(new Vector2(player.direction, 0));
			Projectile.NewProjectile(source, position, aim * 6f, ModContent.ProjectileType<DecoyLantern>(),
				damage, 3f, player.whoAmI);
		}
		return true;
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
			CreateRecipe().AddIngredient<SpiritEssence>(8).AddIngredient(bar, 4)
				.AddTile(TileID.Anvils).Register();
		}
	}
}

public class DecoyBowPlayer : ModPlayer
{
	public int Shots { get; set; }

	public override void UpdateDead() => Shots = 0;
}

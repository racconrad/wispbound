using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Forest;

namespace Wispbound.Content.Items.Weapons.Forest;

public class WaywardLantern : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.DefaultToMagicWeapon(ModContent.ProjectileType<WaywardWisp>(), 32, 1f, false);
		Item.width = 24;
		Item.height = 34;
		Item.damage = 26;
		Item.mana = 8;
		Item.knockBack = 2f;
		Item.channel = true;
		Item.UseSound = SoundID.Item8;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 60);
	}

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient<SpiritEssence>(10).AddIngredient(bar, 5)
				.AddTile(TileID.Anvils).Register();
		}
	}
}

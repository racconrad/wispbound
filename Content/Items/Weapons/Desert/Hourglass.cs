using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Desert;

namespace Wispbound.Content.Items.Weapons.Desert;

public class Hourglass : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.DefaultToMagicWeapon(ModContent.ProjectileType<HourglassPulse>(), 26, 11f, true);
		Item.width = 26;
		Item.height = 34;
		Item.damage = 19;
		Item.mana = 9;
		Item.knockBack = 2f;
		Item.UseSound = SoundID.Item8;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 65);
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient(ItemID.AntlionMandible, 5).AddIngredient(bar, 6)
				.AddTile(TileID.Anvils).Register();
		}
	}
}

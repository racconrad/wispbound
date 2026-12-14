using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Storm;

namespace Wispbound.Content.Items.Weapons.Storm;

public class KamaitachiSickle : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 29;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 20;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1, silver: 50);
	}

	public override bool AltFunctionUse(Player player) => true;

	public override bool CanUseItem(Player player) {
		bool dash = player.altFunctionUse == 2;
		if (dash && !player.GetModPlayer<KamaitachiPlayer>().CanDash)
			return false;

		// The dash swing is only for show: the damage comes from the wind cuts.
		Item.noMelee = dash;
		return true;
	}

	public override bool? UseItem(Player player) {
		if (player.altFunctionUse == 2 && Main.myPlayer == player.whoAmI)
			player.GetModPlayer<KamaitachiPlayer>().StartDash(player.GetSource_ItemUse(Item), player.GetWeaponDamage(Item), player.GetWeaponKnockback(Item));
		return true;
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient<StormShard>(12).AddIngredient(bar, 8)
				.AddTile(TileID.Anvils).Register();
		}
	}
}

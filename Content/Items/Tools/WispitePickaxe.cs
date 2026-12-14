using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Tools.Wispite;

namespace Wispbound.Content.Items.Tools
{
	public class WispitePickaxe : ModItem
	{
		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 12;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 2f;
			Item.pick = 80;
			Item.useTime = 10;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.value = Item.sellPrice(silver: 60);
			Item.rare = ItemRarityID.Green;
		}

		public override void HoldItem(Player player) => WispiteToolFx.Hold(player);

		public override void MeleeEffects(Player player, Rectangle hitbox) => WispiteToolFx.Swing(hitbox);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispiteBar>(11).AddTile(TileID.Anvils).Register();
		}
	}
}

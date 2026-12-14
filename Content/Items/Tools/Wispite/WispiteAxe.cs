using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Tools.Wispite
{
	public class WispiteAxe : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 30;
			Item.damage = 8;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 4.5f;
			Item.axe = 11;
			Item.useTime = 17;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 45);
		}

		public override void HoldItem(Player player) => WispiteToolFx.Hold(player);

		public override void MeleeEffects(Player player, Rectangle hitbox) => WispiteToolFx.Swing(hitbox);

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(9).AddIngredient<SpiritEssence>(2).AddTile(TileID.Anvils).Register();
	}
}

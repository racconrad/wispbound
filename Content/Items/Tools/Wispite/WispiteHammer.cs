using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Tools.Wispite
{
	public class WispiteHammer : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = Item.height = 38;
			Item.damage = 9;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5.5f;
			Item.hammer = 55;
			Item.useTime = 22;
			Item.useAnimation = 27;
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
			CreateRecipe().AddIngredient<WispiteBar>(10).AddIngredient<SpiritEssence>(2).AddTile(TileID.Anvils).Register();
	}
}

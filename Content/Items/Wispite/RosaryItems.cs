using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.Items.Wispite
{
	public abstract class RosaryItem : ModItem
	{
		protected abstract int Tier { get; }
		protected abstract Point Size { get; }

		public override void SetDefaults() {
			Item.DefaultToAccessory(Size.X, Size.Y);
			Item.rare = Tier == 1 ? ItemRarityID.Orange : Tier == 2 ? ItemRarityID.LightRed : ItemRarityID.Lime;
			Item.value = Item.sellPrice(gold: Tier * 2);
		}

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
			equippedItem.ModItem is not RosaryItem || incomingItem.ModItem is not RosaryItem;

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<WispTrinketPlayer>().Rosary = Tier;
			player.GetAttackSpeed(DamageClass.Melee) += Tier == 1 ? 0.08f : 0.12f;
			if (Tier < 2) return;
			player.autoReuseGlove = true;
			if (Tier < 3) return;
			// Fire Gauntlet parity.
			player.GetDamage(DamageClass.Melee) += 0.12f;
			player.meleeScaleGlove = true;
			player.kbGlove = true;
			player.magmaStone = true;
		}
	}

	public class MonkRosary : RosaryItem
	{
		protected override int Tier => 1;
		protected override Point Size => new(20, 24);

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(10).AddIngredient(ItemID.Silk, 10).AddTile(TileID.Anvils).Register();
	}

	public class AsceticRosary : RosaryItem
	{
		protected override int Tier => 2;
		protected override Point Size => new(20, 28);

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<MonkRosary>().AddIngredient(ItemID.FeralClaws).AddTile(TileID.TinkerersWorkbench).Register();
	}

	public class EnlightenedRosary : RosaryItem
	{
		protected override int Tier => 3;
		protected override Point Size => new(26, 30);

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<AsceticRosary>().AddIngredient(ItemID.FireGauntlet).AddIngredient<ThresholdCore>()
				.AddTile(TileID.TinkerersWorkbench).Register();
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.Items.Wispite
{
	public abstract class KnotItem : ModItem
	{
		protected abstract int Tier { get; }
		protected abstract Point Size { get; }

		public override void SetDefaults() {
			Item.DefaultToAccessory(Size.X, Size.Y);
			Item.rare = Tier == 1 ? ItemRarityID.Orange : Tier == 2 ? ItemRarityID.LightRed : ItemRarityID.Lime;
			Item.value = Item.sellPrice(gold: Tier * 2);
		}

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
			equippedItem.ModItem is not KnotItem || incomingItem.ModItem is not KnotItem;

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<WispTrinketPlayer>().Knot = Tier;
			float reach = 0.05f + Tier * 0.05f;
			player.whipRangeMultiplier += reach;
			player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += reach;
			if (Tier < 2) return;
			player.maxMinions += Tier - 1;
			if (Tier < 3) return;
			// Papyrus Scarab parity.
			player.GetDamage(DamageClass.Summon) += 0.15f;
			player.GetKnockback(DamageClass.Summon) += 2f;
		}
	}

	public class PilgrimKnot : KnotItem
	{
		protected override int Tier => 1;
		protected override Point Size => new(24, 24);

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(6).AddIngredient(ItemID.Silk, 10).AddTile(TileID.Anvils).Register();
	}

	public class AsceticKnot : KnotItem
	{
		protected override int Tier => 2;
		protected override Point Size => new(28, 28);

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<PilgrimKnot>().AddIngredient(ItemID.PygmyNecklace).AddTile(TileID.TinkerersWorkbench).Register();
	}

	public class EnlightenedKnot : KnotItem
	{
		protected override int Tier => 3;
		protected override Point Size => new(28, 30);

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<AsceticKnot>().AddIngredient(ItemID.PapyrusScarab).AddIngredient<ThresholdCore>()
				.AddTile(TileID.TinkerersWorkbench).Register();
	}
}

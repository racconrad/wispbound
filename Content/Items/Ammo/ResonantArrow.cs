using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Ammo
{
	public abstract class ResonantArrow : ModItem, IMarkSource
	{
		public abstract Mark Mark { get; }
		protected abstract int ArrowType { get; }
		protected abstract int Damage { get; }

		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 28;
			Item.damage = Damage;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 2f;
			Item.shoot = ArrowType;
			Item.shootSpeed = 3.5f;
			Item.ammo = AmmoID.Arrow;
			Item.consumable = true;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 10);
		}

		protected Recipe ArrowRecipe<TMaterial>() where TMaterial : ModItem =>
			CreateRecipe(50).AddIngredient(ItemID.WoodenArrow, 50).AddIngredient<TMaterial>().AddTile(TileID.Anvils);
	}
}

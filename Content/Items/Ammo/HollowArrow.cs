using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ammo;

namespace Wispbound.Content.Items.Ammo
{
	public class HollowArrow : ResonantArrow
	{
		public override Mark Mark => Mark.Void;
		protected override int ArrowType => ModContent.ProjectileType<HollowArrowProjectile>();
		protected override int Damage => 9;

		public override void AddRecipes() =>
			ArrowRecipe<VoidEssence>().AddIngredient(ItemID.WormTooth).Register();
	}
}

using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ammo;

namespace Wispbound.Content.Items.Ammo
{
	public class StaticArrow : ResonantArrow
	{
		public override Mark Mark => Mark.Static;
		protected override int ArrowType => ModContent.ProjectileType<StaticArrowProjectile>();
		protected override int Damage => 9;

		public override void AddRecipes() =>
			ArrowRecipe<StormShard>().AddIngredient(ItemID.Feather).Register();
	}
}

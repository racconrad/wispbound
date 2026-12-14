using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ammo;

namespace Wispbound.Content.Items.Ammo
{
	public class FacetArrow : ResonantArrow
	{
		public override Mark Mark => Mark.Shard;
		protected override int ArrowType => ModContent.ProjectileType<FacetArrowProjectile>();
		protected override int Damage => 9;

		public override void AddRecipes() =>
			ArrowRecipe<PrismShard>().AddIngredient(ItemID.AntlionMandible).Register();
	}
}

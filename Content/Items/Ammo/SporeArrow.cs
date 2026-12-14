using Wispbound.Common.Systems;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ammo;

namespace Wispbound.Content.Items.Ammo
{
	public class SporeArrow : ResonantArrow
	{
		public override Mark Mark => Mark.Spore;
		protected override int ArrowType => ModContent.ProjectileType<SporeArrowProjectile>();
		protected override int Damage => 9;

		public override void AddRecipes() =>
			ArrowRecipe<SporeGland>().AddRecipeGroup(MaterialRecipes.EvilChunk).Register();
	}
}

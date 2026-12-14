using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ammo;

namespace Wispbound.Content.Items.Ammo
{
	public class WispArrow : ResonantArrow
	{
		public override Mark Mark => Mark.Haunt;
		protected override int ArrowType => ModContent.ProjectileType<WispArrowProjectile>();
		protected override int Damage => 9;

		public override void AddRecipes() =>
			ArrowRecipe<SpiritEssence>().AddIngredient(ItemID.Bone).Register();
	}
}

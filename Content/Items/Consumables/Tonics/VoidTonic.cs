using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Tonics;

namespace Wispbound.Content.Items.Consumables.Tonics
{
	public class VoidTonic : ElementalTonic
	{
		protected override int BuffType => ModContent.BuffType<VoidTonicBuff>();

		public override void AddRecipes() {
			TonicRecipe<VoidEssence>(ItemID.BlackLens, ItemID.Deathweed).Register();
		}
	}
}

using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Tonics;

namespace Wispbound.Content.Items.Consumables.Tonics
{
	public class HauntTonic : ElementalTonic
	{
		protected override int BuffType => ModContent.BuffType<HauntTonicBuff>();

		public override void AddRecipes() {
			TonicRecipe<SpiritEssence>(ItemID.Lens, ItemID.Daybloom).Register();
		}
	}
}

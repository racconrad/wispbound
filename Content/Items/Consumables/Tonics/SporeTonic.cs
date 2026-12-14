using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Tonics;

namespace Wispbound.Content.Items.Consumables.Tonics
{
	public class SporeTonic : ElementalTonic
	{
		protected override int BuffType => ModContent.BuffType<SporeTonicBuff>();

		public override void AddRecipes() {
			TonicRecipe<SporeGland>(ItemID.Stinger, ItemID.Moonglow).Register();
			TonicRecipe<SporeGland>(ItemID.FishingSeaweed, ItemID.Moonglow).Register();
		}
	}
}

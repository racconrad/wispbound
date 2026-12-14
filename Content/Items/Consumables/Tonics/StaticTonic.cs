using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Tonics;

namespace Wispbound.Content.Items.Consumables.Tonics
{
	public class StaticTonic : ElementalTonic
	{
		protected override int BuffType => ModContent.BuffType<StaticTonicBuff>();

		public override void AddRecipes() {
			TonicRecipe<StormShard>(ItemID.Feather, ItemID.Fireblossom).Register();
		}
	}
}

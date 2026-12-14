using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Tonics;

namespace Wispbound.Content.Items.Consumables.Tonics
{
	public class ShardTonic : ElementalTonic
	{
		protected override int BuffType => ModContent.BuffType<ShardTonicBuff>();

		public override void AddRecipes() {
			TonicRecipe<PrismShard>(ItemID.AntlionMandible, ItemID.Blinkroot).Register();
		}
	}
}

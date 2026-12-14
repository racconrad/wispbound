using Terraria.ID;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.Items.Events;

public class SluiceKey : EventSummonItem
{
	protected override EventId Event => EventId.MillFlood;

	public override void AddRecipes() {
		CreateRecipe().AddIngredient<SporeGland>(9).AddRecipeGroup(RecipeGroupID.IronBar, 4)
			.AddTile(TileID.Anvils).Register();
	}
}

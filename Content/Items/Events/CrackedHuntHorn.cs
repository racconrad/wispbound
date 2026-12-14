using Terraria.ID;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.Items.Events;

public class CrackedHuntHorn : EventSummonItem
{
	protected override EventId Event => EventId.WildHunt;

	public override void AddRecipes() {
		CreateRecipe().AddIngredient(ItemID.SoulofNight, 6).AddIngredient<VeilShard>(12).AddIngredient<SpiritEssence>(10)
			.AddTile(TileID.MythrilAnvil).Register();
	}
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Prism;

namespace Wispbound.Common.Systems.Prism;

// Things the game only gives as drops, made possible after Plantera with sap. None of them comes from the dungeon.
public class PrismRecipes : ModSystem
{
	private static readonly int[] Drops = [ItemID.VenusMagnum, ItemID.NettleBurst, ItemID.GrenadeLauncher, ItemID.FlowerPow,
		ItemID.LeafBlower, ItemID.WaspGun, ItemID.Seedler, ItemID.Uzi, ItemID.Yelets];

	public override void AddRecipes() {
		foreach (int drop in Drops)
			Recipe.Create(drop).AddIngredient<MireSap>(12).AddIngredient(ItemID.ChlorophyteBar, 12).AddTile(TileID.MythrilAnvil)
				.AddCondition(Condition.DownedPlantera).Register();
	}
}

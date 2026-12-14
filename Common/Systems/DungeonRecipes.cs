using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems;

/// <summary>The hard dungeon's ectoplasm can remake some of the first dungeon's loot; every vanilla drop stays.</summary>
public class DungeonRecipes : ModSystem
{
	public override void AddRecipes() {
		foreach (int item in new[] { ItemID.Muramasa, ItemID.CobaltShield, ItemID.AquaScepter, ItemID.MagicMissile, ItemID.Handgun })
			Recipe.Create(item).AddIngredient(ItemID.Ectoplasm, 4).AddIngredient(ItemID.Bone, 25)
				.AddTile(TileID.MythrilAnvil).Register();
	}
}

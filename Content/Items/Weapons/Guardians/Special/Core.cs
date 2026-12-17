using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians.Special;

// What the four special guardians' cores become in Hard Mode: one weapon each, one core and one kind of soul apiece.
internal static class Core
{
	public static Recipe Forge<TCore>(ModItem result, int soul, int bars = 12) where TCore : ModItem =>
		result.CreateRecipe().AddIngredient<TCore>().AddIngredient(soul, 15).AddIngredient(ItemID.HallowedBar, bars).AddTile(TileID.MythrilAnvil);
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Keepers;

// The keepers' materials buy the drop that did not come: a kill's worth of pages or links makes about one piece.
public class KeeperRecipes : ModSystem
{
	public override void AddRecipes() {
		Pages<ArchiveTome>(20, ItemID.SpellTome, 1);
		Pages<ReadingLamp>(15, ItemID.Candle, 1);
		Links<ShackleBlade>(18, ItemID.Shackle, 1);
		Links<LinkBow>(18, ItemID.Chain, 20);
		Links<TollTome>(18, ItemID.Bell, 1);
		Links<WardenStaff>(18, ItemID.Bone, 30);
		Links<CustodianShackle>(12, ItemID.Shackle, 2);
	}

	private static void Pages<T>(int pages, int other, int count) where T : ModItem =>
		Recipe.Create(ModContent.ItemType<T>()).AddIngredient<LibrarianPage>(pages).AddIngredient(other, count)
			.AddTile(TileID.Bookcases).Register();

	private static void Links<T>(int links, int other, int count) where T : ModItem =>
		Recipe.Create(ModContent.ItemType<T>()).AddIngredient<CustodianLink>(links).AddIngredient(other, count)
			.AddTile(TileID.MythrilAnvil).Register();
}

using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Utilities;

namespace Wispbound.Common.Systems.Sky.Islands;

// The chest the game put on an island: its look and its contents move to the new one.
internal sealed class IslandLoot(ushort type, int style, Item[] items)
{
	// Only for a place where the game failed to leave its chest: the usual sky treasure.
	public static IslandLoot Fallback() => new(TileID.Containers, 13,
		new[] { new Item(WorldGen.genRand.Next(new[] { ItemID.Starfury, ItemID.ShinyRedBalloon, ItemID.LuckyHorseshoe })) });

	public static IslandLoot Take(Chest chest) {
		Tile tile = Main.tile[chest.x, chest.y];
		return new IslandLoot(tile.TileType, tile.TileFrameX / 36, chest.item.Select(item => item.Clone()).ToArray());
	}

	/// <summary>x, y: top left of the two by two cells, already free and standing on something.</summary>
	public void Place(int x, int y) {
		for (int dx = 0; dx < 2; dx++)
			for (int dy = 0; dy < 2; dy++) {
				Tile tile = Main.tile[x + dx, y + dy];
				tile.HasTile = true;
				tile.TileType = type;
				tile.TileFrameX = (short)(style * 36 + dx * 18);
				tile.TileFrameY = (short)(dy * 18);
			}
		int index = Chest.CreateChest(x, y);
		if (index < 0) return;
		for (int i = 0; i < items.Length && i < Main.chest[index].item.Length; i++)
			Main.chest[index].item[i] = items[i];
	}
}

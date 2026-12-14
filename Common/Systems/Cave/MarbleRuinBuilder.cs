using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Common.Systems.Cave;

// Turns a blueprint into tiles, furnished with vanilla's marble set.
internal static class MarbleRuinBuilder
{
    public static void Build(string[] plan, int left, int top) {
        int height = plan.Length, width = plan[0].Length;
        // Structure first, so every object has its floor, ceiling or wall when it is placed.
        for (int row = 0; row < height; row++) {
            for (int col = 0; col < width; col++) {
                int x = left + col, y = top + row;
                Tile tile = Main.tile[x, y];
                ushort wall = tile.WallType;
                tile.ClearEverything();
                tile.WallType = wall;
                // Patchy back wall inside the ruin, so it reads as an old room rather than a clean box.
                if (row >= 2 && row < height - 2 && col > 1 && col < width - 2 && !WorldGen.genRand.NextBool(6))
                    tile.WallType = WallID.MarbleBlock;
                switch (plan[row][col]) {
                    case '#': Solid(x, y, TileID.MarbleBlock); break;
                    case 'G': Solid(x, y, TileID.GoldBrick); break;
                    case 'C': Solid(x, y, TileID.MarbleColumn); break;
                    case 'x':
                        Solid(x, y, TileID.MarbleBlock);
                        tile.IsHalfBlock = true;
                        break;
                    case '~':
                        tile.LiquidAmount = 255;
                        tile.LiquidType = LiquidID.Water;
                        break;
                }
            }
        }
        Erode(plan, left, top);
        // Bottom-up, so every object finds its floor already placed.
        for (int row = height - 1; row >= 0; row--) {
            for (int col = 0; col < width; col++) {
                int x = left + col, y = top + row;
                switch (plan[row][col]) {
                    case 'T':
                        Main.tile[x, y].WallType = WallID.MarbleBlock; // a torch with no wall behind it falls off
                        WorldGen.PlaceTile(x, y, TileID.Torches, true, true);
                        break;
                    case 'P': WorldGen.PlacePot(x, y, TileID.Pots, WorldGen.genRand.Next(3)); break;
                    case 'H': Chest(x, y); break;
                    case 'S': Furnish(x, y, ItemID.AngelStatue, false); break;
                    case 'R': Furnish(x, y, ItemID.ArmorStatue, false); break;
                    case 'k': Furnish(x, y, ItemID.MarbleLamp, false); break;
                    case 'F': Furnish(x, y, WorldGen.genRand.Next(new[] { ItemID.AnkhBanner, ItemID.SnakeBanner, ItemID.OmegaBanner }), true); break;
                }
            }
        }
        WorldGen.RangeFrame(left - 1, top - 1, left + width + 1, top + height + 1);
    }

    // Time did the rest: bricks above the floor crumble at random, and a column loses its top now and then.
    private static void Erode(string[] plan, int left, int top) {
        for (int row = 0; row < plan.Length - 2; row++)
            for (int col = 0; col < plan[0].Length; col++) {
                char c = plan[row][col];
                bool column = c == 'C' && (row == 0 || plan[row - 1][col] != 'C');
                if ((c is '#' or 'G' && WorldGen.genRand.NextBool(6)) || (column && WorldGen.genRand.NextBool(3))) {
                    Tile tile = Main.tile[left + col, top + row];
                    tile.HasTile = false;
                }
            }
    }

    private static void Solid(int x, int y, ushort type) {
        Tile tile = Main.tile[x, y];
        tile.HasTile = true;
        tile.TileType = type;
    }

    // (x, y) is the object's bottom-left tile, or its top-left one when it hangs.
    internal static void Furnish(int x, int y, int itemType, bool hanging) {
        Item item = ContentSamples.ItemsByType[itemType];
        TileObjectData data = TileObjectData.GetTileData(item.createTile, item.placeStyle);
        if (data is null) return;
        int top = hanging ? y : y - data.Height + 1;
        WorldGen.PlaceObject(x + data.Origin.X, top + data.Origin.Y, item.createTile, true, item.placeStyle);
    }

    private static void Chest(int x, int y) {
        int index = WorldGen.PlaceChest(x, y, (ushort)ModContent.TileType<FaeChestTile>());
        if (index < 0) return;
        int[] armor = { ItemID.GladiatorHelmet, ItemID.GladiatorBreastplate, ItemID.GladiatorLeggings };
        (int Type, int Stack)[] loot = {
            (armor[WorldGen.genRand.Next(armor.Length)], 1),
            (ItemID.Javelin, WorldGen.genRand.Next(40, 81)),
            (ItemID.HealingPotion, WorldGen.genRand.Next(3, 7)),
            (ItemID.GoldCoin, WorldGen.genRand.Next(1, 4)),
            (ItemID.Marble, WorldGen.genRand.Next(20, 51)),
        };
        for (int slot = 0; slot < loot.Length; slot++) {
            Main.chest[index].item[slot].SetDefaults(loot[slot].Type);
            Main.chest[index].item[slot].stack = loot[slot].Stack;
        }
    }
}

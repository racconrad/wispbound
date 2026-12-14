using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Cave;

// Loose remains scattered through marble and granite caves: broken columns, relics on the floor, lanterns above.
internal static class CaveRelics
{
    public static void Scatter(ushort rock, ushort column, int[] standing, int hanging) {
        for (int x = 40; x < Main.maxTilesX - 40; x++) {
            for (int y = (int)Main.worldSurface; y < Main.UnderworldLayer - 40; y++) {
                if (!CaveDecor.Free(x, y) || CaveDecor.Protected(x, y)) continue;
                if (CaveDecor.Has(x, y + 1, rock) && CaveDecor.Solid(x, y + 1)) {
                    if (WorldGen.genRand.NextBool(45)) Column(x, y, column, WorldGen.genRand.Next(2, 6));
                    else if (standing.Length > 0 && WorldGen.genRand.NextBool(70))
                        MarbleRuinBuilder.Furnish(x, y, WorldGen.genRand.Next(standing), false);
                }
                else if (hanging > 0 && CaveDecor.Has(x, y - 1, rock) && WorldGen.genRand.NextBool(60))
                    MarbleRuinBuilder.Furnish(x, y, hanging, true);
            }
        }
    }

    private static void Column(int x, int y, ushort type, int height) {
        for (int k = 0; k < height; k++) {
            if (!CaveDecor.Free(x, y - k) || CaveDecor.Protected(x, y - k)) return;
            Tile tile = Main.tile[x, y - k];
            tile.HasTile = true;
            tile.TileType = type;
            WorldGen.SquareTileFrame(x, y - k);
        }
    }
}

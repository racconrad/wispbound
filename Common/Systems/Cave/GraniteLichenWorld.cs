using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles.Cave;

namespace Wispbound.Common.Systems.Cave;

// Pale lichen on granite floors, ceilings and walls, so the stone is not only crystals and veins.
public class GraniteLichenWorld : ModSystem
{
    public override void PostWorldGen() {
        ushort lichen = (ushort)ModContent.TileType<GraniteLichenTile>();
        for (int x = 20; x < Main.maxTilesX - 20; x++) {
            for (int y = (int)Main.rockLayer; y < Main.UnderworldLayer - 20; y++) {
                if (!WorldGen.genRand.NextBool(22) || !CaveDecor.Free(x, y)) continue;
                int side = CaveDecor.GrowthSide(x, y, TileID.Granite);
                if (side >= 0 && !CaveDecor.Near(x, y, lichen)) CaveDecor.Grow(x, y, side, lichen, WorldGen.genRand.Next(3));
            }
        }
    }
}

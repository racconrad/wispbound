using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Content.Tiles.Cave;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Common.Systems.Cave;

// Green caves: stretches of existing stone caves overgrown with vanilla moss and a grass back wall,
// with ferns, flowers, fungus, ivy and the odd glowing vine.
public class GreenCaveWorld : ModSystem
{
    private const int Rx = 30, Ry = 18;

    public override void PostWorldGen() {
        if (!WorldFeatures.GreenCaves) return;
        int wanted = Math.Max(8, Main.maxTilesX / 280), made = 0;
        for (int attempt = 0; attempt < 4000 && made < wanted; attempt++) {
            int x = WorldGen.genRand.Next(80, Main.maxTilesX - 80);
            int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.UnderworldLayer - 60);
            if (!Suitable(x, y)) continue;
            Overgrow(x, y);
            Plant(x, y);
            made++;
        }
    }

    private static bool Inside(int dx, int dy) => dx * dx / (float)(Rx * Rx) + dy * dy / (float)(Ry * Ry) < 1f;

    // A real cave (a good share of open air) in ordinary stone, away from the dungeon and other structures.
    private static bool Suitable(int x, int y) {
        if (!GenVars.structures.CanPlace(new Microsoft.Xna.Framework.Rectangle(x - Rx, y - Ry, Rx * 2, Ry * 2))) return false;
        int air = 0, stone = 0, samples = 0;
        for (int dx = -Rx; dx <= Rx; dx += 3) {
            for (int dy = -Ry; dy <= Ry; dy += 3) {
                Tile tile = Main.tile[x + dx, y + dy];
                if (Main.wallDungeon[tile.WallType] || tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Lava) return false;
                samples++;
                if (!tile.HasTile) air++;
                else if (tile.TileType is TileID.Stone or TileID.Dirt) stone++;
            }
        }
        return air > samples / 4 && stone > samples / 4;
    }

    private static void Overgrow(int x, int y) {
        for (int dx = -Rx; dx <= Rx; dx++) {
            for (int dy = -Ry; dy <= Ry; dy++) {
                if (!Inside(dx, dy)) continue;
                int i = x + dx, j = y + dy;
                Tile tile = Main.tile[i, j];
                if (!tile.HasTile) {
                    if (!WorldGen.genRand.NextBool(7)) tile.WallType = WallID.GrassUnsafe;
                }
                else if (tile.TileType is TileID.Stone or TileID.Dirt && Exposed(i, j))
                    tile.TileType = TileID.GreenMoss;
            }
        }
        WorldGen.RangeFrame(x - Rx - 1, y - Ry - 1, x + Rx + 1, y + Ry + 1);
    }

    private static bool Exposed(int x, int y) =>
        !Main.tile[x - 1, y].HasTile || !Main.tile[x + 1, y].HasTile || !Main.tile[x, y - 1].HasTile || !Main.tile[x, y + 1].HasTile;

    internal static void Plant(int x, int y) {
        ushort fern = (ushort)ModContent.TileType<CrystalFernTile>();
        ushort bloom = (ushort)ModContent.TileType<GeodeBloomTile>();
        ushort fungus = (ushort)ModContent.TileType<QuartzFungusTile>();
        ushort ivy = (ushort)ModContent.TileType<MarbleIvyTile>();
        ushort glow = (ushort)ModContent.TileType<GlowVineTile>();
        ushort cap = (ushort)ModContent.TileType<LanternCapTile>();
        ushort ring = (ushort)ModContent.TileType<FairyRingTile>();
        ushort blight = (ushort)ModContent.TileType<BlightBloomTile>();
        for (int dx = -Rx; dx <= Rx; dx++) {
            for (int dy = -Ry; dy <= Ry; dy++) {
                int i = x + dx, j = y + dy;
                if (!Inside(dx, dy) || !CaveDecor.Free(i, j)) continue;
                int style = WorldGen.genRand.Next(3), roll = WorldGen.genRand.Next(100);
                if (CaveDecor.Has(i, j + 1, TileID.GreenMoss)) {
                    if (CaveDecor.Has(i - 1, j, fern) || CaveDecor.Has(i - 1, j, bloom) || CaveDecor.Has(i - 1, j, fungus)) continue;
                    if (roll < 40) CaveDecor.Plant(i, j, fern, style);
                    else if (roll < 52) CaveDecor.Plant(i, j, bloom, style);
                    else if (roll < 60) CaveDecor.Plant(i, j, fungus, style);
                    else if (roll < 72) CaveDecor.Plant(i, j, cap, style % 2);
                    else if (roll < 82) CaveDecor.Plant(i, j, ring, 0);
                    else if (roll < 90) CaveDecor.Plant(i, j, blight, style % 2);
                }
                else if (CaveDecor.Has(i, j - 1, TileID.GreenMoss) && !CaveDecor.Has(i - 1, j, ivy) && !CaveDecor.Has(i - 1, j, glow)) {
                    if (roll < 30) CaveDecor.Vine(i, j, WorldGen.genRand.Next(1, 5), ivy, style);
                    else if (roll < 38) CaveDecor.Vine(i, j, WorldGen.genRand.Next(1, 4), glow, style);
                }
            }
        }
    }
}

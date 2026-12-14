using System;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Systems.Cave;

// Small hand-sized remains scattered through marble caves between the big ruins: broken columns, arches,
// shrines, altars and rubble. Every piece rolls its own height, damage and furniture, so no two read alike.
internal static class MarbleFeatures
{
    private delegate bool Feature(int x, int floorY);

    private static readonly Feature[] All = { BrokenColumn, Arch, Shrine, Altar, Rubble, StatueNiche };

    public static void Scatter() {
        int wanted = Main.maxTilesX / 160, made = 0; // ~26 in a small world, ~52 in a large one
        for (int attempt = 0; attempt < 400000 && made < wanted; attempt++) {
            int x = WorldGen.genRand.Next(60, Main.maxTilesX - 60);
            int y = WorldGen.genRand.Next((int)Main.worldSurface + 20, Main.UnderworldLayer - 40);
            if (!Floor(x, y) || !GenVars.structures.CanPlace(new Microsoft.Xna.Framework.Rectangle(x - 6, y - 10, 13, 10))) continue;
            if (All[WorldGen.genRand.Next(All.Length)](x, y)) {
                GenVars.structures.AddProtectedStructure(new Microsoft.Xna.Framework.Rectangle(x - 6, y - 10, 13, 10), 4);
                WorldGen.RangeFrame(x - 8, y - 12, x + 8, y + 2);
                made++;
            }
        }
    }

    // A marble floor tile at (x, y) with open, liquid-free air above it.
    private static bool Floor(int x, int y) =>
        CaveDecor.Has(x, y, TileID.Marble) && Clear(x, y - 1, 1, 1);

    private static bool Clear(int x, int top, int halfWidth, int height) {
        for (int i = x - halfWidth; i <= x + halfWidth; i++)
            for (int j = top - height + 1; j <= top; j++) {
                if (!WorldGen.InWorld(i, j, 10)) return false;
                Tile t = Main.tile[i, j];
                if (t.HasTile || t.LiquidAmount > 0) return false;
            }
        return true;
    }

    private static bool Flat(int x, int y, int halfWidth) {
        for (int i = x - halfWidth; i <= x + halfWidth; i++)
            if (!Main.tile[i, y].HasTile || !Main.tileSolid[Main.tile[i, y].TileType]) return false;
        return true;
    }

    private static void Put(int x, int y, ushort type) {
        Tile t = Main.tile[x, y];
        t.HasTile = true;
        t.TileType = type;
        t.Slope = SlopeType.Solid;
        t.IsHalfBlock = false;
    }

    // One column snapped at a random height, its top lying in pieces beside it.
    private static bool BrokenColumn(int x, int y) {
        int height = WorldGen.genRand.Next(3, 8);
        if (!Clear(x, y - 1, 2, height + 1)) return false;
        for (int j = 1; j <= height; j++) Put(x, y - j, TileID.MarbleColumn);
        int side = WorldGen.genRand.NextBool() ? 1 : -1;
        int fallen = WorldGen.genRand.Next(1, 3);
        for (int i = 1; i <= fallen; i++)
            if (Flat(x + side * (i + 1), y, 0)) Put(x + side * (i + 1), y - 1, TileID.MarbleBlock);
        return true;
    }

    // Two pillars and a lintel; the lintel may have fallen in, leaving one side standing.
    private static bool Arch(int x, int y) {
        int half = WorldGen.genRand.Next(2, 4), height = WorldGen.genRand.Next(5, 8);
        if (!Flat(x, y, half) || !Clear(x, y - 1, half, height + 1)) return false;
        bool collapsed = WorldGen.genRand.NextBool(3);
        for (int j = 1; j <= height; j++) {
            Put(x - half, y - j, TileID.MarbleColumn);
            if (!collapsed || j <= height / 2) Put(x + half, y - j, TileID.MarbleColumn);
        }
        for (int i = -half; i <= half; i++) {
            if (collapsed && i > 0) { if (WorldGen.genRand.NextBool()) Put(x + i, y - 1, TileID.MarbleBlock); continue; }
            Put(x + i, y - height - 1, TileID.MarbleBlock);
        }
        return true;
    }

    // A raised step with a statue on it, lit by a lamp or candelabra; sometimes a pot left as an offering.
    private static bool Shrine(int x, int y) {
        if (!Flat(x, y, 2) || !Clear(x, y - 1, 2, 5)) return false;
        for (int i = -2; i <= 2; i++) Put(x + i, y - 1, i is -2 or 2 ? TileID.MarbleBlock : TileID.GoldBrick);
        WorldGen.RangeFrame(x - 3, y - 3, x + 3, y + 1);
        int statue = WorldGen.genRand.Next(new[] { ItemID.AngelStatue, ItemID.SwordStatue, ItemID.ShieldStatue, ItemID.SpearStatue });
        MarbleRuinBuilder.Furnish(x - 1, y - 2, statue, false);
        if (WorldGen.genRand.NextBool()) MarbleRuinBuilder.Furnish(x + 3, y - 1, ItemID.MarbleCandelabra, false);
        else WorldGen.PlacePot(x + 3, y - 1, TileID.Pots, WorldGen.genRand.Next(3));
        return true;
    }

    // A gold slab on two marble feet with a candle burning on it.
    private static bool Altar(int x, int y) {
        if (!Flat(x, y, 2) || !Clear(x, y - 1, 2, 4)) return false;
        Put(x - 1, y - 1, TileID.MarbleBlock);
        Put(x + 1, y - 1, TileID.MarbleBlock);
        for (int i = -2; i <= 2; i++) Put(x + i, y - 2, TileID.GoldBrick);
        WorldGen.RangeFrame(x - 3, y - 4, x + 3, y + 1);
        MarbleRuinBuilder.Furnish(x, y - 3, ItemID.MarbleCandle, false);
        return true;
    }

    // A heap of fallen blocks, slopes and a stub of column: something stood here once.
    private static bool Rubble(int x, int y) {
        int half = WorldGen.genRand.Next(2, 4);
        if (!Flat(x, y, half) || !Clear(x, y - 1, half, 3)) return false;
        for (int i = -half; i <= half; i++) {
            int pile = Math.Max(0, half - Math.Abs(i) - WorldGen.genRand.Next(2));
            for (int j = 1; j <= pile; j++) Put(x + i, y - j, WorldGen.genRand.NextBool(4) ? TileID.MarbleColumn : TileID.MarbleBlock);
            if (pile > 0 && WorldGen.genRand.NextBool(3)) { Tile top = Main.tile[x + i, y - pile]; top.IsHalfBlock = true; }
        }
        return true;
    }

    // A statue set into a little marble frame, with a lamp beside it.
    private static bool StatueNiche(int x, int y) {
        if (!Flat(x, y, 2) || !Clear(x, y - 1, 2, 5)) return false;
        for (int j = 1; j <= 4; j++) { Put(x - 2, y - j, TileID.MarbleColumn); Put(x + 2, y - j, TileID.MarbleColumn); }
        for (int i = -2; i <= 2; i++) Put(x + i, y - 5, TileID.MarbleBlock);
        MarbleRuinBuilder.Furnish(x - 1, y - 1, WorldGen.genRand.NextBool() ? ItemID.ArmorStatue : ItemID.AngelStatue, false);
        if (WorldGen.genRand.NextBool()) MarbleRuinBuilder.Furnish(x + 3, y - 1, ItemID.MarbleLamp, false);
        return true;
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;
using Wispbound.Content.Tiles.Granite;

namespace Wispbound.Common.Systems.Cave;

// Placing growths on cave surfaces during world generation.
internal static class CaveDecor
{
    public static bool Free(int x, int y) => WorldGen.InWorld(x, y, 10) && !Main.tile[x, y].HasTile && Main.tile[x, y].LiquidAmount == 0;

    public static bool Solid(int x, int y) {
        if (!WorldGen.InWorld(x, y, 10)) return false;
        Tile tile = Main.tile[x, y];
        return tile.HasTile && !tile.IsActuated && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType] &&
            !tile.IsHalfBlock && tile.Slope == SlopeType.Solid;
    }

    public static bool Protected(int x, int y) {
        Rectangle area = new(x - 1, y - 1, 3, 3);
        return !GenVars.structures.CanPlace(area) || WorldStructure.ContainsProtectedTiles(area);
    }

    public static bool Has(int x, int y, ushort type) => WorldGen.InWorld(x, y, 10) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == type;

    public static bool Neighbour(int x, int y, ushort type) =>
        Has(x - 1, y, type) || Has(x + 1, y, type) || Has(x, y - 1, type) || Has(x, y + 1, type);

    private static void Set(int x, int y, ushort type, int frameX, int frameY) {
        Tile tile = Main.tile[x, y];
        tile.ClearTile();
        tile.HasTile = true;
        tile.TileType = type;
        tile.TileFrameX = (short)frameX;
        tile.TileFrameY = (short)frameY;
    }

    // The 2x2 growth with top-left (x, y) stands on solid rock on both tiles of its side: 0 floor, 1 ceiling, 2 left, 3 right.
    public static bool Supported(int x, int y, int side) => side switch {
        0 => Solid(x, y + 2) && Solid(x + 1, y + 2),
        1 => Solid(x, y - 1) && Solid(x + 1, y - 1),
        2 => Solid(x - 1, y) && Solid(x - 1, y + 1),
        _ => Solid(x + 2, y) && Solid(x + 2, y + 1)
    };

    public static bool Grow(int x, int y, int side, ushort type, int style, bool respectStructures = true) {
        if (!Supported(x, y, side)) return false;
        for (int dx = 0; dx < 2; dx++)
            for (int dy = 0; dy < 2; dy++)
                if (!Free(x + dx, y + dy) || respectStructures && Protected(x + dx, y + dy)) return false;
        for (int dx = 0; dx < 2; dx++)
            for (int dy = 0; dy < 2; dy++)
                Set(x + dx, y + dy, type, style * 36 + dx * 18, side * 36 + dy * 18);
        return true;
    }

    // A floor decoration with its bottom-left at (x, y). Cave floors are mostly sloped, so the rock under it is levelled,
    // and with `level` a floor dip up to two tiles deep is filled with the same rock so wide pieces fit uneven caves.
    public static bool Furnishing(int x, int y, int width, int height, ushort rock, ushort type, int style, bool level = false) {
        for (int i = x; i < x + width; i++) {
            if (!Has(i, y + 1, rock) && !(level && (Has(i, y + 2, rock) || Has(i, y + 3, rock)))) return false;
            for (int j = y - height + 1; j <= y; j++)
                if (!Free(i, j) || Protected(i, j)) return false;
        }
        for (int i = x; i < x + width; i++) {
            for (int j = y + 1; j <= y + 2 && !Has(i, j, rock); j++) {
                Tile fill = Main.tile[i, j];
                fill.HasTile = true;
                fill.TileType = rock;
            }
            Tile floor = Main.tile[i, y + 1];
            floor.Slope = SlopeType.Solid;
            floor.IsHalfBlock = false;
        }
        return WorldGen.PlaceObject(x + width / 2, y, type, true, style) && Has(x, y, type);
    }

    // First side of the 2x2 at (x, y) with rock on it, or -1; the rock must be of the given tile type when one is asked for.
    public static int GrowthSide(int x, int y, int? rock = null) {
        for (int side = 0; side < 4; side++) {
            if (!Supported(x, y, side)) continue;
            Point probe = side switch { 0 => new Point(x, y + 2), 1 => new Point(x, y - 1), 2 => new Point(x - 1, y), _ => new Point(x + 2, y) };
            if (rock is null || Has(probe.X, probe.Y, (ushort)rock.Value)) return side;
        }
        return -1;
    }

    public static bool Near(int x, int y, ushort type) {
        for (int dx = -2; dx <= 3; dx++)
            for (int dy = -2; dy <= 3; dy++)
                if (Has(x + dx, y + dy, type)) return true;
        return false;
    }

    // Vanilla decorations know how to frame and survive themselves; we only choose where.
    public static bool Vanilla(int x, int y, ushort type, int style, bool respectStructures = true) {
        if (!Free(x, y) || SupportSide(x, y) < 0 || respectStructures && Protected(x, y)) return false;
        WorldGen.PlaceTile(x, y, type, true, true, -1, style);
        WorldGen.SquareTileFrame(x, y);
        return Has(x, y, type);
    }

    // A 2x2 plant with its bottom-left corner at (x, y); Terraria checks the anchors and sets the frames.
    public static bool Plant(int x, int y, ushort type, int style, bool respectStructures = true) {
        if (!Free(x, y) || !Free(x + 1, y) || respectStructures && (Protected(x, y) || Protected(x + 1, y))) return false;
        return WorldGen.PlaceObject(x, y, type, true, 0, 0, style) && Has(x, y, type);
    }

    // A vine of 2x2 pieces hanging from the ceiling at (x, y); returns how many pieces hung.
    public static int Vine(int x, int y, int pieces, ushort type, int style, bool respectStructures = true) {
        if (!Solid(x, y - 1) && !Solid(x + 1, y - 1) || respectStructures && (Protected(x, y) || Protected(x + 1, y))) return 0;
        int count = 0;
        while (count < pieces && Free(x, y + count * 2) && Free(x + 1, y + count * 2) &&
               Free(x, y + count * 2 + 1) && Free(x + 1, y + count * 2 + 1)) count++;
        for (int k = 0; k < count; k++)
            for (int dx = 0; dx < 2; dx++)
                for (int dy = 0; dy < 2; dy++)
                    Set(x + dx, y + k * 2 + dy, type, style * 36 + dx * 18, (k == count - 1 ? 36 : 0) + dy * 18);
        return count;
    }

    // Which side of a free tile has solid rock (floor first), or -1.
    public static int SupportSide(int x, int y) {
        for (int side = 0; side < 4; side++) {
            Point offset = GraniteCrystalTile.SupportOffset(side);
            if (Solid(x + offset.X, y + offset.Y)) return side;
        }
        return -1;
    }
}

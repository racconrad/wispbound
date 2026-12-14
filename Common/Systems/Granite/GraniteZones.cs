using System;

namespace Wispbound.Common.Systems.Granite;

// Granite caves come in five moods, laid out in wide wobbly patches so a cave keeps one colour for a good stretch.
internal static class GraniteZones
{
    public const int Blue = 0, Violet = 1, Amber = 2, Frost = 3, Dormant = 4, Count = 5;
    private static readonly int[] Table = { Blue, Blue, Blue, Blue, Blue, Blue, Violet, Violet, Violet, Violet,
        Amber, Amber, Amber, Frost, Frost, Frost, Frost, Dormant, Dormant, Dormant };

    private static uint Hash(int x, int y) {
        uint value = unchecked((uint)x * 374761393u + (uint)y * 668265263u + 1013904223u);
        value = (value ^ (value >> 13)) * 1274126177u;
        return value ^ (value >> 16);
    }

    public static int At(int x, int y) {
        int wx = x + (int)(14 * Math.Sin(y * 0.045)), wy = y + (int)(10 * Math.Sin(x * 0.037));
        return Table[(int)(Hash(Math.DivRem(wx, 52, out int rx) - (rx < 0 ? 1 : 0), Math.DivRem(wy, 44, out int ry) - (ry < 0 ? 1 : 0)) % (uint)Table.Length)];
    }
}

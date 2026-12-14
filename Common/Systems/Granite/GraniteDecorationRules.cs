namespace Wispbound.Common.Systems.Granite;

internal static class GraniteDecorationRules
{
    public static bool CanGrow(bool granite, bool occupied, bool liquid, bool protectedArea, bool solidSupport) =>
        granite && !occupied && !liquid && !protectedArea && solidSupport;

    private static uint Hash(int x, int y) {
        uint value = unchecked((uint)x * 374761393u + (uint)y * 668265263u);
        value = (value ^ (value >> 13)) * 1274126177u;
        return value ^ (value >> 16);
    }

    // One tile in twenty holds a crack of its own, half of them small ones.
    public static bool HasVein(int x, int y) => Hash(x, y) % 20 == 0;
    public static bool Small(int x, int y) => (Hash(x, y) >> 20) % 2 == 0;

    // Now and then the four tiles of an even-aligned 2x2 block share one large crack.
    public static bool HasLarge(int x, int y) => Hash((x >> 1) * 7 + 3001, (y >> 1) * 13 + 5003) % 40 == 0;

    // Shape, mirroring and strength read different bits than HasVein, so every combination shows up.
    public static int Variant(int x, int y) => (int)((Hash(x, y) >> 8) % 3);
    public static int Flip(int x, int y) => (int)((Hash(x, y) >> 12) % 4);
    public static bool Bright(int x, int y) => (Hash(x, y) >> 17) % 4 == 0;
}

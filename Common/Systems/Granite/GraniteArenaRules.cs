namespace Wispbound.Common.Systems.Granite;

internal enum GraniteCell { Air, Shell, Platform }

internal static class GraniteArenaRules
{
    public const int Width = 120, Height = 72;
    public static bool CanPlace(int x, int y, int worldWidth, int worldHeight, int granite,
        bool protectedStructure, bool importantTiles, bool liquids) => false;
    public static GraniteCell Cell(int x, int y) => GraniteCell.Air;
    public static bool CanSummon(bool alive, bool granite, bool active, bool beacon, bool capacity) => false;
    public static int AnimationBank(bool secondPhase, int tick, bool paused) => 0;
}

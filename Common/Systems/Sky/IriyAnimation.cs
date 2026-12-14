namespace Wispbound.Common.Systems.Sky;

internal static class IriyAnimation
{
    public const int FramesPerBank = 6;
    // The sheet stores one image per drawn pose (0-6) and the six steps of the death dissolve (7-12);
    // the other frames are those images nudged. Storing 13 instead of 48 saves 18 MB of memory.
    public const int ImageCount = 13;
    private const int ArtPixel = 2;

    // Nudges in art pixels.
    private static readonly (int X, int Y)[] Bob = { (0, 0), (0, -1), (1, -2), (0, -3), (-1, -2), (-1, -1) };
    private static readonly (int X, int Y)[] Shiver = { (0, 0), (1, 0), (0, 1), (-1, 0), (0, -1), (1, 1) };
    private static readonly (int X, int Y)[] Recoil = { (3, 0), (2, 0), (2, 1), (1, 1), (1, 0), (0, 0) };
    private static readonly (int Image, int X, int Y)[] Tell = { (0, 0, 0), (0, 0, -1), (1, 0, 0), (1, 0, 1), (1, 1, 0), (1, -1, -1) };
    private static readonly (int Image, int X, int Y)[] Recover = { (2, 0, 0), (3, 0, 0), (3, 0, -1), (3, 0, -2), (0, 0, -1), (0, 0, 0) };

    // Which image to show for a step of a bank, and how far to move it on screen.
    public static (int Image, int X, int Y) Frame(int bank, int step, bool solar, bool diving = false) {
        step = step < 0 ? 0 : step >= FramesPerBank ? FramesPerBank - 1 : step;
        (int image, int x, int y) = bank switch {
            1 => Tell[step],
            // Alkonost's pose 2 is the dive; while she only sings she keeps her wings spread (pose 4).
            2 => (solar && !diving ? 4 : 2, Shiver[step].X, Shiver[step].Y),
            3 => Recover[step],
            4 => (4, Bob[step].X, Bob[step].Y),
            5 => (5, Bob[step].X, Bob[step].Y),
            // Struck, each sister is thrown back, away from the way she faces.
            6 => (6, (solar ? -1 : 1) * Recoil[step].X, Recoil[step].Y),
            7 => (7 + step, 0, 0),
            _ => (0, Bob[step].X, Bob[step].Y),
        };
        return (image, x * ArtPixel, y * ArtPixel);
    }

    public static int Bank(int clock, int phase, bool solar, bool hurt, bool dying) {
        if (dying) return 7;
        if (hurt) return 6;
        if (clock < 0) return phase == 2 ? 5 : 4;
        if (!IriyScore.IsVoiceActive(clock, phase, solar)) return 0;
        int beat = IriyScore.Beat(clock);
        if (beat < IriyScore.TellTicks) return 1;
        return beat < IriyScore.RecoveryTick ? 2 : 3;
    }
}

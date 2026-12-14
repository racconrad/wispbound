using System;

namespace Wispbound.Common.Systems.Sky;

internal static class IriyScore
{
    public const int VerseTicks = 240;
    // The score: the six solo patterns, with the twins' joint crossing after the second and the fifth.
    public const int Duet = 6;
    // The sisters' joint song: they join, spin and build a fire between them while spirits appear.
    public const int Eclipse = 7;
    private static readonly int[] Order = { 0, 1, Duet, 2, 3, Eclipse, 4, 5 };
    // The lone survivor sings only her own half.
    private static readonly int[] SoloOrder = { 0, 1, 2, 3, 4, 5 };
    public const int PatternCount = 8;
    public const int TellTicks = 48;
    public const int RecoveryTick = 180;
    public const int OpeningTicks = 120;
    public const int MourningTicks = 90;

    public static int PhaseFor(int phase, int life, int maxLife, int living) =>
        living < 2 ? 2 : Math.Max(phase, life <= maxLife * 0.6f ? 1 : 0);

    public static bool IsVoiceActive(int clock, int phase, bool solar) =>
        clock >= 0 && (phase > 0 || Attack(clock, phase) is Duet or Eclipse || (clock / VerseTicks % 2 == 0) == solar);

    public static int Attack(int clock, int phase) => phase == 2
        ? SoloOrder[Math.Max(0, clock) / VerseTicks % SoloOrder.Length]
        : Order[Math.Max(0, clock) / (phase == 0 ? VerseTicks * 2 : VerseTicks) % PatternCount];

    public static int Beat(int clock) => Math.Max(0, clock) % VerseTicks;

    // Alkonost's dive: announced for DiveStart ticks, then a fast pass; the lone sister dives a second time the other way.
    public const int DiveStart = 56, DiveTicks = 48, SecondDiveStart = 128;

    public static bool IsDive(int beat, bool solo) =>
        beat is >= DiveStart and < DiveStart + DiveTicks || solo && beat is >= SecondDiveStart and < SecondDiveStart + DiveTicks;

    public static bool CanContact(int clock, int phase, bool solar) =>
        solar && IsVoiceActive(clock, phase, solar) && (Attack(clock, phase) == 0 && Beat(clock) is >= TellTicks and < 120 ||
            Attack(clock, phase) == 1 && IsDive(Beat(clock), phase == 2));

    public static bool CanSummon(bool hardmode, bool playerAlive, bool active, bool location, bool egg) =>
        hardmode && playerAlive && !active && location && egg;

    public static bool WaveHits(float x, float y, float left, float top, float width, float height) {
        if (top + height < y - 9f || top > y + 9f) return false;
        return left + width > x - 450f && left < x - 92f || left + width > x + 92f && left < x + 450f;
    }

    public static int NextDeathMask(int mask, bool solar) => mask | (solar ? 1 : 2);
}

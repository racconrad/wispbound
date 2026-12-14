using System;
using System.Collections.Generic;

namespace Wispbound.Common.Systems.Cave;

internal enum GardenCell { Outside, Shell, Air }

internal readonly record struct GardenBlob(int Dx, int Dy, int Rx, int Ry);

// An irregular chamber: a few overlapping ellipses around the origin, wrapped in a shell of the given thickness.
internal static class MineralGardenLayout
{
    public const int Shell = 3, Reach = 34;

    public static List<GardenBlob> Blobs(int seed) {
        Random rng = new(seed);
        List<GardenBlob> blobs = new() { new GardenBlob(0, 0, rng.Next(12, 18), rng.Next(7, 11)) };
        for (int i = rng.Next(2, 5); i > 0; i--)
            blobs.Add(new GardenBlob(rng.Next(-14, 15), rng.Next(-5, 6), rng.Next(6, 12), rng.Next(5, 9)));
        return blobs;
    }

    public static GardenCell Cell(List<GardenBlob> blobs, int dx, int dy) {
        bool shell = false;
        foreach (GardenBlob b in blobs) {
            double ex = (dx - b.Dx) / (double)b.Rx, ey = (dy - b.Dy) / (double)b.Ry;
            if (ex * ex + ey * ey < 1) return GardenCell.Air;
            double ox = (dx - b.Dx) / (double)(b.Rx + Shell), oy = (dy - b.Dy) / (double)(b.Ry + Shell);
            shell |= ox * ox + oy * oy <= 1;
        }
        return shell ? GardenCell.Shell : GardenCell.Outside;
    }
}

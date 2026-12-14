using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx.Kit;

// Hard-edged light shapes built from 2x2 blocks, so particles keep Terraria's pixel size instead of showing a soft
// texture stretched to a size it was never drawn at. Positions are in the world.
// Every shape is drawn in runs (one draw per row of a disc, one per straight stretch of a line), never block by block:
// with a few hundred particles alive, per-block draws cost tens of thousands of calls a frame.
internal sealed class PixelShapes : ModSystem
{
    private static readonly Rectangle One = new(0, 0, 1, 1);
    private const int CheckerWidth = 1024;
    // Two rows of 2x2 blocks, the second offset by one block: a run of either row is a checkered stripe.
    private static Texture2D checker;

    public override void Load() {
        if (Main.dedServ) return;
        Main.QueueMainThreadAction(() => {
            checker = new Texture2D(Main.instance.GraphicsDevice, CheckerWidth, 4);
            Color[] data = new Color[CheckerWidth * 4];
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < CheckerWidth; x++)
                    data[y * CheckerWidth + x] = ((x / 2 + y / 2) & 1) == 0 ? Color.White : Color.Transparent;
            checker.SetData(data);
        });
    }

    public override void Unload() {
        Texture2D old = checker;
        checker = null;
        if (old != null) Main.QueueMainThreadAction(old.Dispose);
    }

    private static int Even(float v) => (int)MathF.Floor(v / 2f) * 2;

    // A filled disc; with checker set only every other block is drawn, which reads as half-transparent smoke.
    public static void Disc(SpriteBatch batch, Vector2 world, float radius, Color color, bool checker = false) {
        if (radius < 1f || color.A == 0 && color.R + color.G + color.B == 0) return;
        Vector2 s = world - Main.screenPosition;
        int cx = Even(s.X), cy = Even(s.Y), r = Math.Max(2, Even(radius));
        Texture2D pixel = TextureAssets.MagicPixel.Value;
        Texture2D pattern = PixelShapes.checker;
        for (int y = -r; y < r; y += 2) {
            int half = Even(MathF.Sqrt(Math.Max(0f, r * r - (y + 1) * (y + 1))));
            if (half <= 0) continue;
            if (!checker || pattern == null) {
                if (!checker) batch.Draw(pixel, new Rectangle(cx - half, cy + y, half * 2, 2), One, color);
                continue;
            }
            // Same parity as a block grid anchored on the disc's centre.
            int row = ((-half + y) / 2 & 1) == 0 ? 0 : 2;
            batch.Draw(pattern, new Rectangle(cx - half, cy + y, half * 2, 2), new Rectangle(0, row, Math.Min(CheckerWidth, half * 2), 2), color);
        }
    }

    // An ellipse outline, one block thick, squashed by aspect.
    public static void Ring(SpriteBatch batch, Vector2 world, float radius, Vector2 aspect, Color color) {
        if (radius < 2f) return;
        Vector2 s = world - Main.screenPosition;
        Texture2D pixel = TextureAssets.MagicPixel.Value;
        int count = Math.Max(12, (int)(MathHelper.TwoPi * radius * Math.Max(aspect.X, aspect.Y) / 2f));
        int lastX = int.MinValue, lastY = int.MinValue;
        for (int i = 0; i < count; i++) {
            float a = i * MathHelper.TwoPi / count;
            int x = Even(s.X + MathF.Cos(a) * radius * aspect.X), y = Even(s.Y + MathF.Sin(a) * radius * aspect.Y);
            if (x == lastX && y == lastY) continue;
            lastX = x;
            lastY = y;
            batch.Draw(pixel, new Rectangle(x, y, 2, 2), One, color);
        }
    }

    // A straight line of 2x2 blocks between two world points; blocks that share a row (or a column, for steep lines)
    // are merged into one rectangle.
    public static void Line(SpriteBatch batch, Vector2 from, Vector2 to, Color color) {
        Vector2 a = from - Main.screenPosition, d = to - from;
        int steps = Math.Max(1, (int)(d.Length() / 2f));
        Texture2D pixel = TextureAssets.MagicPixel.Value;
        bool flat = MathF.Abs(d.X) >= MathF.Abs(d.Y);
        int runX = 0, runY = 0, runLength = 0;
        for (int i = 0; i <= steps; i++) {
            Vector2 p = a + d * (i / (float)steps);
            int x = Even(p.X), y = Even(p.Y);
            bool joins = runLength > 0 && (flat ? y == runY && x == runX + runLength : x == runX && y == runY + runLength);
            bool back = runLength > 0 && (flat ? y == runY && x == runX - 2 : x == runX && y == runY - 2);
            if (joins) { runLength += 2; continue; }
            if (back) {
                if (flat) runX -= 2; else runY -= 2;
                runLength += 2;
                continue;
            }
            if (runLength > 0 && x == (flat ? runX + runLength - 2 : runX) && y == (flat ? runY : runY + runLength - 2)) continue;
            Flush(batch, pixel, flat, runX, runY, runLength, color);
            runX = x;
            runY = y;
            runLength = 2;
        }
        Flush(batch, pixel, flat, runX, runY, runLength, color);
    }

    private static void Flush(SpriteBatch batch, Texture2D pixel, bool flat, int x, int y, int length, Color color) {
        if (length <= 0) return;
        batch.Draw(pixel, flat ? new Rectangle(x, y, length, 2) : new Rectangle(x, y, 2, length), One, color);
    }
}

using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Rays;

internal static partial class RayVfx
{
    private static void Neutral(RayDraw ray) =>
        ray.Sprite(TextureAssets.MagicPixel, new Rectangle(0, 0, 1, 1), ray.Length * 0.5f, 0f,
            ray.Length, ray.Width, ray.Color, 0.18f);
}

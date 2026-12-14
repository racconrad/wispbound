using Microsoft.Xna.Framework;
using Wispbound.Common.Systems.Granite;

namespace Wispbound.Content.Tiles.Granite;

internal static class GraniteZoneLook
{
    private static readonly Vector3[] Crystals = { new(0.1f, 0.22f, 0.4f), new(0.25f, 0.11f, 0.4f), new(0.4f, 0.22f, 0.07f), new(0.27f, 0.4f, 0.45f), new(0.03f, 0.03f, 0.05f) };
    private static readonly Vector3[] Veins = { new(0.03f, 0.09f, 0.2f), new(0.1f, 0.04f, 0.2f), new(0.2f, 0.1f, 0.025f), new(0.12f, 0.2f, 0.24f), Vector3.Zero };
    private static readonly Color[] Glows = { new(110, 190, 255), new(190, 130, 255), new(255, 190, 100), new(200, 245, 255), Color.Transparent };

    public static Vector3 Crystal(int zone) => Crystals[zone];
    public static Vector3 Vein(int zone) => Veins[zone];
    public static Color Glow(int zone) => Glows[zone];
    public static bool Lit(int zone) => zone != GraniteZones.Dormant;
}

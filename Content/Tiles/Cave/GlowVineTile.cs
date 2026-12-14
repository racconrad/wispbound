using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Cave;

public class GlowVineTile : CaveVineTile
{
    protected override Color Map => new(60, 190, 160);
    protected override int DustKind => DustID.GlowingMushroom;
    protected override Vector3 Light => new(0.05f, 0.25f, 0.21f);
    protected override Color? Mote => new Color(100, 240, 210);
}

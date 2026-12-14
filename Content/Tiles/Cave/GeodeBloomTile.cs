using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Cave;

// The garden's showpiece flower; also placeable by hand.
public class GeodeBloomTile : CavePlantTile
{
    protected override int Width => 2;
    protected override int Height => 4;
    protected override Color Map => new(240, 120, 210);
    protected override int DustKind => DustID.PinkTorch;
    protected override Vector3 Light => new(0.25f, 0.12f, 0.2f);
    protected override Color Mote => new Color(255, 170, 230);
}

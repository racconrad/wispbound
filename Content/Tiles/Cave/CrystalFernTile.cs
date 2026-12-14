using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Cave;

public class CrystalFernTile : CavePlantTile
{
    protected override int Width => 4;
    protected override int Height => 4;
    protected override Color Map => new(70, 170, 100);
    protected override int DustKind => DustID.GrassBlades;
    protected override Vector3 Light => new(0.06f, 0.2f, 0.2f);
    protected override Color Mote => new Color(130, 240, 230);
}

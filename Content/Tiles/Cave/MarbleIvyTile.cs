using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Cave;

public class MarbleIvyTile : CaveVineTile
{
    protected override Color Map => new(70, 140, 70);
    protected override int DustKind => DustID.GrassBlades;
}

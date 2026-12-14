using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Cave;

public class QuartzFungusTile : CavePlantTile
{
    protected override Color Map => new(190, 160, 230);
    protected override int DustKind => DustID.PurpleTorch;
    protected override Vector3 Light => new(0.15f, 0.1f, 0.22f);
    protected override Color Mote => new Color(220, 190, 255);
}

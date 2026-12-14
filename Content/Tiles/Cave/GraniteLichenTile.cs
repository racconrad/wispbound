using Microsoft.Xna.Framework;
using Terraria.ID;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Cave;

public class GraniteLichenTile : CaveGrowthTile
{
    protected override Color Map => new(60, 160, 130);
    protected override int DustKind => DustID.GlowingMushroom;
    protected override Vector3 Light => new(0.04f, 0.15f, 0.12f);

    public override void NearbyEffects(int i, int j, bool closer) {
        if (closer) FaeTileVisuals.TrySpawnMote(i, j, new Color(130, 230, 180), 0.0015f);
    }
}

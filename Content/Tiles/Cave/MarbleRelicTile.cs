using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Cave;

// Large marble remains: a headless robed statue, a cracked altar with an offering bowl, a toppled capital (3x3).
public class MarbleRelicTile : CaveDecorTile
{
    protected override int Width => 6;
    protected override int Height => 6;

    public override void SetStaticDefaults() {
        base.SetStaticDefaults();
        DustType = DustID.Marble;
        AddMapEntry(new Color(210, 206, 220), CreateMapEntryName());
    }
}

public class MarbleTorsoItem : CaveDecorItem<MarbleRelicTile> { protected override int Style => 0; }
public class MarbleAltarItem : CaveDecorItem<MarbleRelicTile> { protected override int Style => 1; }
public class MarbleCapitalItem : CaveDecorItem<MarbleRelicTile> { protected override int Style => 2; }

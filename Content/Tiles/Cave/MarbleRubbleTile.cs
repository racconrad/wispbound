using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Cave;

// Fallen marble on cave floors: a column drum, a cornice block with pebbles, cracked slabs (6x4).
public class MarbleRubbleTile : CaveDecorTile
{
    protected override int Width => 6;
    protected override int Height => 4;

    public override void SetStaticDefaults() {
        base.SetStaticDefaults();
        DustType = DustID.Marble;
        AddMapEntry(new Color(190, 186, 200), CreateMapEntryName());
    }
}

public class MarbleDrumItem : CaveDecorItem<MarbleRubbleTile> { protected override int Style => 0; }
public class MarbleCorniceItem : CaveDecorItem<MarbleRubbleTile> { protected override int Style => 1; }
public class MarbleSlabItem : CaveDecorItem<MarbleRubbleTile> { protected override int Style => 2; }

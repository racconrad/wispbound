using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Wispbound.Content.Tiles.Cave;

// A floor decoration in a few styles, one tile sheet per type. Breaking it drops the item of its style.
public abstract class CaveDecorTile : ModTile
{
    protected abstract int Width { get; }
    protected abstract int Height { get; }

    public override void SetStaticDefaults() {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.newTile.Width = Width;
        TileObjectData.newTile.Height = Height;
        TileObjectData.newTile.Origin = new Terraria.DataStructures.Point16(Width / 2, Height - 1);
        TileObjectData.newTile.CoordinateHeights = new int[Height];
        System.Array.Fill(TileObjectData.newTile.CoordinateHeights, 16);
        TileObjectData.newTile.AnchorBottom = new Terraria.DataStructures.AnchorData(Terraria.Enums.AnchorType.SolidTile, Width, 0);
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newTile.DrawYOffset = 2;
        TileObjectData.addTile(Type);
        HitSound = SoundID.Tink;
    }
}

public abstract class CaveDecorItem<T> : ModItem where T : ModTile
{
    protected abstract int Style { get; }

    public override void SetDefaults() {
        Item.DefaultToPlaceableTile(ModContent.TileType<T>(), Style);
        Item.value = Item.sellPrice(silver: 10);
        Item.rare = ItemRarityID.Blue;
    }
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Granite;

// A large crystal cluster standing on granite floors, drawn at Terraria's pixel scale.
// Five colour zones of three styles each (style = zone * 3 + shape); the zone is read from the frame, so every crystal
// keeps its colour.
public class GraniteCrystalTile : ModTile
{
    public const int Width = 5, Height = 4;

    public static Point SupportOffset(int side) => side switch {
        0 => new Point(0, 1), 1 => new Point(0, -1),
        2 => new Point(-1, 0), _ => new Point(1, 0)
    };

    private static int Zone(int i, int j) => System.Math.Min(4, Main.tile[i, j].TileFrameX / (Width * 18 * 3));

    public override void SetStaticDefaults() {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileLavaDeath[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
        TileObjectData.newTile.Width = Width;
        TileObjectData.newTile.Height = Height;
        TileObjectData.newTile.Origin = new Point16(Width / 2, Height - 1);
        TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16];
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, Width, 0);
        TileObjectData.addTile(Type);
        DustType = DustID.BlueCrystalShard;
        HitSound = SoundID.Shatter;
        AddMapEntry(new Color(89, 143, 235), CreateMapEntryName());
        RegisterItemDrop(ItemID.Granite);
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
        Vector3 light = GraniteZoneLook.Crystal(Zone(i, j));
        r = light.X; g = light.Y; b = light.Z;
    }

    public override void NearbyEffects(int i, int j, bool closer) {
        int zone = Zone(i, j);
        if (closer && GraniteZoneLook.Lit(zone)) FaeTileVisuals.TrySpawnMote(i, j, GraniteZoneLook.Glow(zone), 0.0014f);
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Wispbound.Common.Systems.Cave;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Cave;

// A plant standing on the ground (2x2 unless a plant says otherwise), in three styles. Terraria handles its frames and survival.
public abstract class CavePlantTile : ModTile
{
    private Asset<Texture2D> glow;

    protected abstract Color Map { get; }
    protected abstract int DustKind { get; }
    protected abstract Vector3 Light { get; }
    protected abstract Color Mote { get; }
    protected virtual int Width => 2;
    protected virtual int Height => 2;

    public override void SetStaticDefaults() {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileLavaDeath[Type] = true;
        Main.tileCut[Type] = true;
        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.newTile.Width = Width;
        TileObjectData.newTile.Height = Height;
        TileObjectData.newTile.Origin = new Terraria.DataStructures.Point16(0, Height - 1);
        TileObjectData.newTile.CoordinateHeights = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Repeat(16, Height));
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newTile.RandomStyleRange = 3;
        TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop, Width, 0);
        TileObjectData.addTile(Type);
        DustType = DustKind;
        HitSound = SoundID.Grass;
        AddMapEntry(Map, CreateMapEntryName());
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
        r = Light.X; g = Light.Y; b = Light.Z;
    }

    public override void NearbyEffects(int i, int j, bool closer) {
        if (closer) FaeTileVisuals.TrySpawnMote(i, j, Mote, 0.0016f);
    }

    // The tip of the plant (top row) moves the most; the root row barely does.
    private float Weight(int i, int j) => 1f - Main.tile[i, j].TileFrameY / 18 % Height / (float)System.Math.Max(1, Height - 1) * 0.65f;

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) {
        if (Main.tile[i, j].IsTileInvisible) return false;
        FloraSway.Draw(i, j, spriteBatch, FloraSway.Texture(i, j), Lighting.GetColor(i, j), Weight(i, j));
        return false;
    }

    public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
        if (Main.tile[i, j].IsTileInvisible) return;
        glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
        FloraSway.DrawGlow(i, j, spriteBatch, glow, Weight(i, j));
    }

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) {
        Tile tile = Main.tile[i, j];
        int left = i - tile.TileFrameX % 36 / 18, top = j - tile.TileFrameY % 36 / 18;
        // Cutting any tile of the plant removes all of it.
        for (int dx = 0; dx < 2; dx++)
            for (int dy = 0; dy < 2; dy++)
                if (!CaveDecor.Has(left + dx, top + dy, Type)) {
                    WorldGen.KillTile(i, j);
                    return false;
                }
        return true;
    }
}

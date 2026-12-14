using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Cave;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Cave;

// A 2x2 growth on the face of a rock: frameX = style * 36 + column * 18, frameY = side * 36 + row * 18
// (side 0 floor, 1 ceiling, 2 left wall, 3 right wall). It lives while both tiles it grows from stay solid.
public abstract class CaveGrowthTile : ModTile
{
    private Asset<Texture2D> glow;

    protected abstract Color Map { get; }
    protected abstract int DustKind { get; }
    protected virtual Vector3 Light => Vector3.Zero;
    protected virtual bool Lit => Light != Vector3.Zero;
    protected virtual SoundStyle Hit => SoundID.Grass;

    public override void SetStaticDefaults() {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileLighted[Type] = Lit;
        Main.tileLavaDeath[Type] = true;
        DustType = DustKind;
        HitSound = Hit;
        AddMapEntry(Map, CreateMapEntryName());
    }

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) {
        Tile tile = Main.tile[i, j];
        if (!CaveDecor.Supported(i - tile.TileFrameX % 36 / 18, j - tile.TileFrameY % 36 / 18, tile.TileFrameY / 36))
            WorldGen.KillTile(i, j);
        return false;
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
        r = Light.X; g = Light.Y; b = Light.Z;
    }

    public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
        if (!Lit || Main.tile[i, j].IsTileInvisible) return;
        glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
        FaeTileVisuals.DrawGlowmask(i, j, glow, spriteBatch, Color.White);
    }
}

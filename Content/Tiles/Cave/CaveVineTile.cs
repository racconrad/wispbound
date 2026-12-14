using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Cave;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Cave;

// A 2x2 piece of a hanging vine. frameX = style * 36 + column * 18, frameY = (0 body, 36 tip) + row * 18.
// A piece lives while a tile above it is solid or another piece, so cutting the root drops the whole strand.
public abstract class CaveVineTile : ModTile
{
    private Asset<Texture2D> glow;

    protected abstract Color Map { get; }
    protected abstract int DustKind { get; }
    protected virtual Vector3 Light => Vector3.Zero;
    protected virtual Color? Mote => null;

    public override void SetStaticDefaults() {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileLighted[Type] = Light != Vector3.Zero;
        Main.tileLavaDeath[Type] = true;
        Main.tileCut[Type] = true;
        DustType = DustKind;
        HitSound = SoundID.Grass;
        AddMapEntry(Map, CreateMapEntryName());
    }

    private bool Held(int x, int y) => CaveDecor.Has(x, y, Type) || CaveDecor.Solid(x, y);

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) {
        Tile tile = Main.tile[i, j];
        int left = i - tile.TileFrameX % 36 / 18, top = j - tile.TileFrameY % 36 / 18;
        bool whole = true;
        for (int dx = 0; dx < 2; dx++)
            for (int dy = 0; dy < 2; dy++)
                whole &= CaveDecor.Has(left + dx, top + dy, Type);
        if (!whole || !Held(left, top - 1) && !Held(left + 1, top - 1)) {
            WorldGen.KillTile(i, j);
            return false;
        }
        bool tip = !CaveDecor.Has(left, top + 2, Type) && !CaveDecor.Has(left + 1, top + 2, Type);
        tile.TileFrameY = (short)((tip ? 36 : 0) + (j - top) * 18);
        return false;
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
        r = Light.X; g = Light.Y; b = Light.Z;
    }

    public override void NearbyEffects(int i, int j, bool closer) {
        if (closer && Mote is Color color) FaeTileVisuals.TrySpawnMote(i, j, color, 0.0012f);
    }

    // The strand is pinned at the ceiling and swings more the further down it hangs.
    private static float Weight(int i, int j) {
        int above = 0;
        while (above < 8 && CaveDecor.Has(i, j - above - 1, Main.tile[i, j].TileType)) above++;
        return Math.Min(above + 1, 7) / 7f * 0.8f;
    }

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) {
        if (Main.tile[i, j].IsTileInvisible) return false;
        FloraSway.Draw(i, j, spriteBatch, FloraSway.Texture(i, j), Lighting.GetColor(i, j), Weight(i, j));
        return false;
    }

    public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
        if (Light == Vector3.Zero || Main.tile[i, j].IsTileInvisible) return;
        glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
        FloraSway.DrawGlow(i, j, spriteBatch, glow, Weight(i, j));
    }
}

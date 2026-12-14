using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Cave;

// Granite stones holding the blue energy of granite elementals: a geode, a veined slab and twin spires.
// Breaking one drops its item (matched by place style), so it can be carried home and placed again.
public class GraniteGlowstoneTile : CaveDecorTile
{
    private Asset<Texture2D> glow;

    protected override int Width => 4;
    protected override int Height => 4;

    public override void SetStaticDefaults() {
        base.SetStaticDefaults();
        Main.tileLighted[Type] = true;
        DustType = DustID.Granite;
        AddMapEntry(new Color(90, 190, 255), CreateMapEntryName());
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
        r = 0.05f; g = 0.18f; b = 0.32f;
    }

    public override void PostDraw(int i, int j, SpriteBatch spriteBatch) {
        if (Main.tile[i, j].IsTileInvisible) return;
        glow ??= ModContent.Request<Texture2D>(Texture + "_Glow");
        FaeTileVisuals.DrawGlowmask(i, j, glow, spriteBatch, Color.White);
    }
}

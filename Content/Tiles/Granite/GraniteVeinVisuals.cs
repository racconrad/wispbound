using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Granite;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Granite;

public class GraniteVeinVisuals : GlobalTile
{
    private Asset<Texture2D> veins, smallVeins, largeVeins;

    public override void SetStaticDefaults() => Main.tileLighted[TileID.Granite] = true;

    private static bool Whole(int i, int j) {
        Tile tile = Main.tile[i, j];
        return tile.HasTile && tile.TileType == TileID.Granite && !tile.IsActuated && !tile.IsHalfBlock && tile.Slope == SlopeType.Solid;
    }

    private static bool Exposed(int i, int j) => !Main.tile[i - 1, j].HasTile || !Main.tile[i + 1, j].HasTile ||
        !Main.tile[i, j - 1].HasTile || !Main.tile[i, j + 1].HasTile;

    private static bool InLargeCrack(int i, int j) {
        if (!GraniteDecorationRules.HasLarge(i, j)) return false;
        bool exposed = false;
        for (int x = i & ~1; x <= (i | 1); x++)
            for (int y = j & ~1; y <= (j | 1); y++) {
                if (!Whole(x, y)) return false;
                exposed |= Exposed(x, y);
            }
        return exposed;
    }

    private static bool VisibleVein(int i, int j, int type) =>
        type == TileID.Granite && WorldGen.InWorld(i, j, 3) &&
        (InLargeCrack(i, j) || GraniteDecorationRules.HasVein(i, j) && Whole(i, j) && Exposed(i, j));

    public override void ModifyLight(int i, int j, int type, ref float r, ref float g, ref float b) {
        if (!VisibleVein(i, j, type)) return;
        float pulse = Pulse(i, j) * (GraniteDecorationRules.Bright(i, j) ? 1.8f : 0.8f);
        Vector3 vein = GraniteZoneLook.Vein(GraniteZones.At(i, j)) * pulse;
        r = vein.X; g = vein.Y; b = vein.Z;
    }

    private static float Pulse(int i, int j) => 0.85f + 0.15f * MathF.Sin(Main.GlobalTimeWrappedHourly * 1.6f + GraniteDecorationRules.Variant(i, j) * 2f + i * 0.31f);

    // Pale blue motes lift off the veins and drift up, so the cave reads as alive and lit from inside.
    public override void NearbyEffects(int i, int j, int type, bool closer) {
        if (Main.dedServ || !Common.Config.Effects.Ambient || !VisibleVein(i, j, type) || !Main.rand.NextBool(GraniteDecorationRules.Bright(i, j) ? 150 : 900)) return;
        int zone = GraniteZones.At(i, j);
        if (!GraniteZoneLook.Lit(zone)) return;
        new RoundGlowParticle(new Vector2(i * 16 + 8, j * 16 + 8), new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), -Main.rand.NextFloat(0.2f, 0.6f)),
            GraniteZoneLook.Glow(zone), 0.5f, 110, 0.99f).Emit();
    }

    public override void PostDraw(int i, int j, int type, SpriteBatch spriteBatch) {
        if (!VisibleVein(i, j, type) || Main.tile[i, j].IsTileInvisible) return;
        veins ??= Sheet("GraniteVeins");
        smallVeins ??= Sheet("GraniteVeinsSmall");
        largeVeins ??= Sheet("GraniteVeinsLarge");
        Vector2 position = new Vector2(i * 16, j * 16) - Main.screenPosition + FaeTileVisuals.TileDrawOffset();
        bool large = InLargeCrack(i, j);
        // A large crack takes its look from the block's top-left tile; each tile draws its own quarter.
        int x = large ? i & ~1 : i, y = large ? j & ~1 : j;
        int zone = GraniteZones.At(x, y), shape = GraniteDecorationRules.Variant(x, y);
        Texture2D sheet = (large ? largeVeins : GraniteDecorationRules.Small(i, j) ? smallVeins : veins).Value;
        Rectangle source = large
            ? new(shape * 34 + (i - x) * 16, zone * 34 + (j - y) * 16, 16, 16)
            : new(shape * 18, zone * 18, 16, 16);
        // Three shapes, each mirrored four ways.
        SpriteEffects flip = large ? SpriteEffects.None : (SpriteEffects)GraniteDecorationRules.Flip(i, j);
        spriteBatch.Draw(sheet, position, source, Color.White, 0f, Vector2.Zero, 1f, flip, 0f);
        if (!GraniteZoneLook.Lit(zone)) return;
        // The same veins again as pure light: the glow without hiding the stone.
        bool bright = GraniteDecorationRules.Bright(x, y);
        Color light = GraniteZoneLook.Glow(zone);
        spriteBatch.Draw(sheet, position, source, new Color(light.R, light.G, light.B, 0) * ((bright ? 0.6f : 0.2f) * Pulse(x, y)),
            0f, Vector2.Zero, 1f, flip, 0f);
    }

    private static Asset<Texture2D> Sheet(string name) => ModContent.Request<Texture2D>("Wispbound/Content/Tiles/Granite/" + name);
}

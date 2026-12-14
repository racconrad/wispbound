using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Content.Tiles.Granite;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles;
using Wispbound.Content.Tiles.Cave;

namespace Wispbound.Common.Systems.Cave;

// Fills every geode chamber and mineral garden cave (and a few loose pockets of stone caves) with ferns, fungus, flowers, vines and crystals.
public class GeodeGardenWorld : ModSystem
{
    private ushort fern, fungus, bloom, vine, geode;

    public override void PostWorldGen() {
        if (!WorldFeatures.GeodePlants) return;
        fern = (ushort)ModContent.TileType<CrystalFernTile>();
        fungus = (ushort)ModContent.TileType<QuartzFungusTile>();
        bloom = (ushort)ModContent.TileType<GeodeBloomTile>();
        vine = (ushort)ModContent.TileType<GlowVineTile>();
        geode = TileID.Amethyst;
        int top = (int)Main.rockLayer, bottom = Main.UnderworldLayer - 20;
        for (int x = 20; x < Main.maxTilesX - 20; x++)
            for (int y = top; y < bottom; y++)
                if (CaveDecor.Free(x, y)) Decorate(x, y, true);
        for (int pocket = 0; pocket < Main.maxTilesX / 90; pocket++) {
            int cx = WorldGen.genRand.Next(60, Main.maxTilesX - 60), cy = WorldGen.genRand.Next(top + 30, bottom - 60);
            for (int x = cx - 14; x <= cx + 14; x++)
                for (int y = cy - 10; y <= cy + 10; y++)
                    if (new Vector2(x - cx, (y - cy) * 1.4f).Length() < 14f && CaveDecor.Free(x, y)) Decorate(x, y, false);
        }
    }

    private bool PlantNear(int x, int y) {
        for (int dx = -2; dx <= 2; dx++)
            for (int dy = -1; dy <= 0; dy++)
                if (CaveDecor.Has(x + dx, y + dy, fern) || CaveDecor.Has(x + dx, y + dy, fungus) || CaveDecor.Has(x + dx, y + dy, bloom)) return true;
        return false;
    }

    private void Decorate(int x, int y, bool chambers) {
        int side = CaveDecor.SupportSide(x, y);
        if (side < 0) return;
        var offset = GraniteCrystalTile.SupportOffset(side);
        Tile support = Main.tile[x + offset.X, y + offset.Y];
        bool inChamber = support.TileType == geode;
        // Plain pockets only dress ordinary stone; chambers only dress their own shell.
        if (chambers ? !inChamber : support.TileType != TileID.Stone) return;
        bool respect = !inChamber;
        int variant = WorldGen.genRand.Next(3);
        int roll = WorldGen.genRand.Next(100);
        if (side == 0) {
            if (PlantNear(x, y)) return;
            if (roll < 22) CaveDecor.Plant(x, y, fern, variant, respect);
            else if (roll < 30) CaveDecor.Plant(x, y, fungus, variant, respect);
            else if (roll < 35) CaveDecor.Plant(x, y, bloom, variant, respect);
            else if (roll < 42) CaveDecor.Vanilla(x, y, TileID.Crystals, variant, respect);
        }
        else if (side == 1) {
            if (CaveDecor.Has(x - 1, y, vine) || CaveDecor.Has(x - 1, y, TileID.Crystals)) return;
            if (roll < 30) CaveDecor.Vine(x, y, WorldGen.genRand.Next(1, 5), vine, variant, respect);
            else if (roll < 38) CaveDecor.Vanilla(x, y, TileID.Crystals, variant, respect);
        }
        else if (roll < 12 && !CaveDecor.Neighbour(x, y, TileID.Crystals)) CaveDecor.Vanilla(x, y, TileID.Crystals, variant, respect);
    }
}

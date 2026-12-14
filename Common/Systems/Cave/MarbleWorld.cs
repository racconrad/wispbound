using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Content.Tiles.Cave;

namespace Wispbound.Common.Systems.Cave;

// Marble caves get a few furnished ruins, loose relics and ivy on their ceilings.
public class MarbleWorld : ModSystem
{
    public override void PostWorldGen() {
        if (!WorldFeatures.MarbleRuins) return;
        // Rare finds: three in a small world, six in a large one, each world starting at a different blueprint.
        int wanted = Math.Max(2, Main.maxTilesX / 2100), made = 0;
        string[][] plans = MarbleRuinLayout.All;
        int first = WorldGen.genRand.Next(plans.Length);
        for (int attempt = 0; attempt < 200000 && made < wanted; attempt++) {
            int x = WorldGen.genRand.Next(60, Main.maxTilesX - 80);
            int y = WorldGen.genRand.Next((int)Main.worldSurface + 20, Main.UnderworldLayer - 40);
            if (!CaveDecor.Has(x, y, TileID.Marble) || !CaveDecor.Free(x, y - 1)) continue;
            string[] plan = plans[(first + made) % plans.Length];
            Rectangle area = new(x - plan[0].Length / 2, y - plan.Length + 2, plan[0].Length, plan.Length);
            if (!Suitable(area)) continue;
            MarbleRuinBuilder.Build(plan, area.X, area.Y);
            GenVars.structures.AddProtectedStructure(area, 8);
            made++;
        }
        MarbleFeatures.Scatter();
        // Fallen marble on the floors: frequent small rubble, rarer large relics. Before the loose vanilla pieces take the room.
        ushort rubble = (ushort)ModContent.TileType<MarbleRubbleTile>(), relic = (ushort)ModContent.TileType<MarbleRelicTile>();
        for (int x = 40; x < Main.maxTilesX - 40; x++)
            for (int y = (int)Main.worldSurface; y < Main.UnderworldLayer - 40; y++) {
                if (!CaveDecor.Has(x, y + 1, TileID.Marble)) continue;
                if (WorldGen.genRand.NextBool(30) && !CaveDecor.Near(x, y, relic))
                    CaveDecor.Furnishing(x, y, 6, 6, TileID.Marble, relic, WorldGen.genRand.Next(3), level: true);
                else if (WorldGen.genRand.NextBool(12) && !CaveDecor.Near(x, y, rubble))
                    CaveDecor.Furnishing(x, y, 6, 4, TileID.Marble, rubble, WorldGen.genRand.Next(3), level: true);
            }
        CaveRelics.Scatter(TileID.Marble, TileID.MarbleColumn,
            new int[] { ItemID.AngelStatue, ItemID.ArmorStatue, ItemID.SwordStatue, ItemID.ShieldStatue, ItemID.SpearStatue,
                ItemID.MarbleCandelabra }, ItemID.MarbleLantern);
        ushort ivy = (ushort)ModContent.TileType<MarbleIvyTile>();
        for (int x = 20; x < Main.maxTilesX - 20; x++)
            for (int y = (int)Main.worldSurface; y < Main.UnderworldLayer - 20; y++)
                if (CaveDecor.Has(x, y, TileID.Marble) && CaveDecor.Free(x, y + 1) && WorldGen.genRand.NextBool(5))
                    CaveDecor.Vine(x, y + 1, WorldGen.genRand.Next(1, 4), ivy, WorldGen.genRand.Next(3));
    }

    // Mostly marble ground and nothing worth keeping: no chests, altars, dungeon, temple, lava or other structures.
    private static bool Suitable(Rectangle area) {
        if (!WorldGen.InWorld(area.Left, area.Top, 20) || !WorldGen.InWorld(area.Right, area.Bottom, 20) ||
            !GenVars.structures.CanPlace(area)) return false;
        int marble = 0;
        for (int i = area.Left - 1; i <= area.Right; i++) {
            for (int j = area.Top - 1; j <= area.Bottom; j++) {
                Tile tile = Main.tile[i, j];
                if (Main.wallDungeon[tile.WallType] || tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Lava) return false;
                if (!tile.HasTile) continue;
                if (Main.tileContainer[tile.TileType] || Main.tileDungeon[tile.TileType] || tile.TileType == TileID.DemonAltar ||
                    tile.TileType == TileID.LihzahrdBrick) return false;
                if (tile.TileType == TileID.Marble) marble++;
            }
        }
        return marble >= area.Width * area.Height / 6;
    }
}

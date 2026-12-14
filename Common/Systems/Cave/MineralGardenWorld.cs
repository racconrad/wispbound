using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Content.Tiles;

namespace Wispbound.Common.Systems.Cave;

// Rare-mineral garden caves: irregular chambers opened next to existing caves so they can be found, lined with geode
// stone (which makes them count as the Geode biome) and studded with gems. GeodeGardenWorld then fills them with plants.
public class MineralGardenWorld : ModSystem
{
    private static readonly ushort[] Gems = {
        TileID.Amethyst, TileID.Amethyst, TileID.Topaz, TileID.Topaz, TileID.Sapphire, TileID.Emerald, TileID.Ruby, TileID.Diamond
    };

    public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
        if (!WorldFeatures.MineralGardens) return;
        int index = tasks.FindIndex(t => t.Name.Equals("Dungeon"));
        index = index >= 0 ? index + 1 : Math.Max(0, tasks.FindIndex(t => t.Name.Equals("Final Cleanup")));
        tasks.Insert(index, new PassLegacy("Wispbound Mineral Garden", Generate));
    }

    private static void Generate(GenerationProgress progress, GameConfiguration configuration) {
        if (Main.netMode == NetmodeID.MultiplayerClient || Main.maxTilesX < 400 || Main.maxTilesY < 200) return;
        progress.Message = Language.GetTextValue("Mods.Wispbound.WorldGen.MineralGarden");
        int wanted = Math.Max(2, Main.maxTilesX / 700), made = 0;
        int top = (int)Main.rockLayer + 30, bottom = Main.UnderworldLayer - 70;
        // Gardens grow in the ground around the jungle.
        int minX = Math.Max(100, GenVars.jungleMinX - 120), maxX = Math.Min(Main.maxTilesX - 100, GenVars.jungleMaxX + 120);
        if (maxX - minX < 200) { minX = 100; maxX = Main.maxTilesX - 100; }
        for (int attempt = 0; attempt < 400 && made < wanted; attempt++) {
            int x = WorldGen.genRand.Next(minX, maxX), y = WorldGen.genRand.Next(top, bottom);
            if (!Suitable(x, y)) continue;
            Carve(x, y, MineralGardenLayout.Blobs(WorldGen.genRand.Next()));
            GenVars.structures.AddProtectedStructure(Area(x, y));
            made++;
        }
    }

    private static Rectangle Area(int x, int y) => new(x - MineralGardenLayout.Reach, y - 20, MineralGardenLayout.Reach * 2, 40);

    // Open ground that touches an existing cave but holds no structure, liquid-heavy lake or dungeon.
    private static bool Suitable(int x, int y) {
        Rectangle area = Area(x, y);
        if (!WorldGen.InWorld(area.Left, area.Top, 20) || !WorldGen.InWorld(area.Right, area.Bottom, 20) ||
            !GenVars.structures.CanPlace(area) || WorldStructure.ContainsProtectedTiles(area)) return false;
        int air = 0, liquid = 0;
        for (int i = area.Left; i < area.Right; i += 2) {
            for (int j = area.Top; j < area.Bottom; j += 2) {
                Tile tile = Main.tile[i, j];
                if (Main.wallDungeon[tile.WallType] || tile.HasTile && (Main.tileDungeon[tile.TileType] || Main.tileFrameImportant[tile.TileType] ||
                    tile.TileType == TileID.LihzahrdBrick)) return false;
                if (!tile.HasTile) air++;
                if (tile.LiquidAmount > 0) liquid++;
            }
        }
        return air is > 40 and < 500 && liquid < 40;
    }

    private static void Carve(int x, int y, List<GardenBlob> blobs) {
        ushort stone = TileID.Stone;
        ushort prismite = TileID.Amethyst;
        for (int dx = -MineralGardenLayout.Reach; dx < MineralGardenLayout.Reach; dx++) {
            for (int dy = -20; dy < 20; dy++) {
                GardenCell cell = MineralGardenLayout.Cell(blobs, dx, dy);
                Tile tile = Main.tile[x + dx, y + dy];
                if (cell == GardenCell.Air) {
                    tile.ClearTile();
                    tile.LiquidAmount = 0;
                }
                else if (cell == GardenCell.Shell && tile.HasTile && Main.tileSolid[tile.TileType]) {
                    tile.TileType = WorldGen.genRand.NextBool(30) ? Gems[WorldGen.genRand.Next(Gems.Length)] : stone;
                }
            }
        }
        for (int dx = -MineralGardenLayout.Reach; dx < MineralGardenLayout.Reach; dx++)
            for (int dy = -20; dy < 20; dy++)
                if (Main.tile[x + dx, y + dy] is { HasTile: true } t && t.TileType == stone && WorldGen.genRand.NextBool(90))
                    WorldGen.OreRunner(x + dx, y + dy, 3, 3, prismite);
    }
}

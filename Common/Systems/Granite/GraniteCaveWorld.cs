using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Content.Tiles.Cave;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;
using Wispbound.Common.Systems.Cave;
using Wispbound.Content.Tiles.Fae;
using Wispbound.Content.Tiles.Granite;

namespace Wispbound.Common.Systems.Granite;

public class GraniteCaveWorld : ModSystem
{
    public static bool LuminousCaves { get; private set; }

    public override void ClearWorld() => LuminousCaves = false;
    public override void OnWorldUnload() => LuminousCaves = false;
    public override void SaveWorldData(TagCompound tag) {
        if (LuminousCaves) tag["luminousGranite"] = true;
    }
    public override void LoadWorldData(TagCompound tag) => LuminousCaves = tag.GetBool("luminousGranite");
    public override void NetSend(BinaryWriter writer) => writer.Write(LuminousCaves);
    public override void NetReceive(BinaryReader reader) => LuminousCaves = reader.ReadBoolean();

    public override void PostWorldGen() {
        LuminousCaves = true;
        ushort glowstone = (ushort)ModContent.TileType<GraniteGlowstoneTile>();
        for (int x = 40; x < Main.maxTilesX - 40; x++)
            for (int y = (int)Main.worldSurface; y < Main.UnderworldLayer - 40; y++)
                if (CaveDecor.Has(x, y + 1, TileID.Granite) && WorldGen.genRand.NextBool(12) && !CaveDecor.Near(x, y, glowstone))
                    CaveDecor.Furnishing(x, y, 4, 4, TileID.Granite, glowstone, WorldGen.genRand.Next(3), level: true);
        CaveRelics.Scatter(TileID.Granite, TileID.GraniteColumn,
            System.Array.Empty<int>(), -1);
        ushort crystal = (ushort)ModContent.TileType<GraniteCrystalTile>();
        ushort cluster = (ushort)ModContent.TileType<FaeCrystalClusterTile>();
        ushort spire = (ushort)ModContent.TileType<FaeCrystalClusterSmallTile>();
        for (int x = 20; x < Main.maxTilesX - 20; x++) {
            for (int y = (int)Main.rockLayer; y < Main.UnderworldLayer - 20; y++) {
                if (!CaveDecor.Free(x, y)) continue;
                // A few teal fae crystals stand on the floors among the zone-coloured ones.
                if (WorldGen.genRand.NextBool(30) && CaveDecor.Has(x, y + 1, TileID.Granite)) {
                    CaveDecor.Plant(x, y, WorldGen.genRand.NextBool(3) ? cluster : spire, WorldGen.genRand.Next(2));
                    continue;
                }
                // Large crystal clusters stand on the floors, kept apart so the cave silhouette stays readable.
                if (!WorldGen.genRand.NextBool(18) || !CaveDecor.Has(x, y + 1, TileID.Granite) || CaveDecor.Near(x, y, crystal)) continue;
                WorldGen.PlaceObject(x, y, crystal, true, GraniteZones.At(x, y) * 3 + WorldGen.genRand.Next(3));
            }
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Structures;

// More living trees, each with a heart chamber among its roots and lights around it.
public class LivingTreeWorld : ModSystem
{
	public override void PostWorldGen() {
		if (!WorldFeatures.BiomeStructures) return;
		int wanted = WorldScale.Roll((1, 1), (1, 2), (1, 2)), made = 0, hearts = 0;
		for (int attempt = 0; attempt < 20000 && made < wanted; attempt++) {
			int x = WorldGen.genRand.Next(300, Main.maxTilesX - 300);
			if (Math.Abs(x - Main.spawnTileX) < 100) continue;
			int y = 50;
			while (y < Main.worldSurface && !(Main.tile[x, y].HasTile && Main.tileSolid[Main.tile[x, y].TileType])) y++;
			if (!Main.tile[x, y].HasTile || Main.tile[x, y].TileType != TileID.Grass) continue;
			// The tree grows from the empty cell above the ground.
			if (Main.tile[x, y - 1].HasTile) WorldGen.KillTile(x, y - 1, noItem: true);
			if (!WorldGen.GrowLivingTree(x, y - 1)) continue;
			made++;
			LivingTreeGlow.Add(Crown(x, y));
			if (LivingTreeHeart.TryBuild(x, y) is { } chamber) {
				LivingTreeGlow.Add(chamber);
				hearts++;
			}
		}
		Mod.Logger.Info($"Structures, living trees: {made}/{wanted}, hearts {hearts}");
	}

	private static Rectangle Crown(int x, int ground) {
		int top = ground;
		for (int i = x - 20; i <= x + 20; i++)
			for (int j = ground - 1; j > Math.Max(20, ground - 150); j--)
				if (j < top && Main.tile[i, j].HasTile && Main.tile[i, j].TileType == TileID.LeafBlock) top = j;
		return new Rectangle(x - 22, top - 4, 45, 32);
	}
}

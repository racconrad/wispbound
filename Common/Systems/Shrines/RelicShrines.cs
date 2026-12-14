using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Shrines;

/// <summary>One hidden shrine for each rusted weapon, in every new world.</summary>
internal static class RelicShrines
{
	// Plinth styles, in the order of the rusted weapons.
	private const int Blade = 0, Bow = 1, Staff = 2, Lash = 3;

	public static void Raise(Mod mod) {
		ClearSwordStones(mod);
		Raise(mod, "blade", ShrineSites.FarFromShimmer(), ShrineStyle.Cavern, Blade);

		if (ShrineSites.UnderGreatTree() is { } roots)
			Raise(mod, "staff", roots, ShrineStyle.Roots, Staff);
		else
			Raise(mod, "staff", ShrineSites.NearShimmer(), ShrineStyle.Shimmer, Staff);

		if (ShrineSites.Jungle() is { } jungle) {
			Raise(mod, "lash", jungle, ShrineStyle.Jungle, Lash);
			ShrineGreatTree.Raise(ShrineBuilder.Area(jungle));
		}
		else
			mod.Logger.Warn("Structures, relic shrine lash: no site");

		if (ShrineSites.Caves() is { } cave)
			Raise(mod, "bow", cave, ShrineSites.IsDesert(cave) ? ShrineStyle.Desert : ShrineStyle.Cavern with { Statue = ShrineStyle.Desert.Statue }, Bow);
		else
			mod.Logger.Warn("Structures, relic shrine bow: no site");
	}

	// The generator also leaves a sword in the stone by other routes than the shrine that is skipped.
	private static void ClearSwordStones(Mod mod) {
		const int SwordStyle = 17, StyleWidth = 54;
		int cleared = 0;
		for (int x = 1; x < Main.maxTilesX - 1; x++)
			for (int y = 1; y < Main.maxTilesY - 1; y++) {
				Tile tile = Main.tile[x, y];
				if (!tile.HasTile || tile.TileType != TileID.LargePiles2 || tile.TileFrameX / StyleWidth != SwordStyle || tile.TileFrameY >= 36)
					continue;
				tile.ClearTile();
				cleared++;
			}
		if (cleared > 0)
			mod.Logger.Info($"Structures, sword stones removed: {cleared / 6}");
	}

	private static void Raise(Mod mod, string name, Point? floor, ShrineStyle style, int relic) {
		if (floor is not { } at) {
			mod.Logger.Warn($"Structures, relic shrine {name}: no site");
			return;
		}
		ShrineBuilder.Build(at, style, relic);
		mod.Logger.Info($"Structures, relic shrine {name}: {at.X},{at.Y}");
	}
}

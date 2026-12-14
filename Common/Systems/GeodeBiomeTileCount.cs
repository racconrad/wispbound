using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Biomes;
using Wispbound.Content.Tiles;

namespace Wispbound.Common.Systems
{
	public class GeodeBiomeTileCount : ModSystem
	{
		public int GeodeTiles { get; private set; }

		public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts) {
			// Geode caves are amethyst in stone; scattered vanilla amethyst never comes close to this many in one view.
			GeodeTiles = tileCounts[TileID.Amethyst];
		}

		public override void OnWorldLoad() => GeodeTiles = 0;
		public override void OnWorldUnload() => GeodeTiles = 0;

		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
			if (Main.netMode == NetmodeID.Server || !Main.LocalPlayer.InModBiome<GeodeBiome>())
				return;
			tileColor = Color.Lerp(tileColor, new Color(211, 173, 236), 0.18f);
			backgroundColor = Color.Lerp(backgroundColor, new Color(144, 104, 180), 0.22f);
		}
	}
}

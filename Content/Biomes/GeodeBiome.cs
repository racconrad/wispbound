using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;

namespace Wispbound.Content.Biomes
{
	public class GeodeBiome : ModBiome
	{
		public override int Music => MusicID.UndergroundHallow;
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
		public override string BestiaryIcon => "Terraria/Images/Item_181";
		public override string BackgroundPath => "Terraria/Images/MapBG1";

		public override bool IsBiomeActive(Player player) =>
			player.Center.Y / 16f >= Main.rockLayer &&
			ModContent.GetInstance<GeodeBiomeTileCount>().GeodeTiles >= 100;
	}
}

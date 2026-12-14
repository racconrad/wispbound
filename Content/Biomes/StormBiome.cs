using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.Biomes
{
	public class StormBiome : ModBiome
	{
		public override int Music => MusicID.Space;
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;
		public override string BestiaryIcon => "Terraria/Images/Item_575";
		public override string BackgroundPath => "Terraria/Images/MapBG1";

		public override bool IsBiomeActive(Player player) => SkyStormNPC.InStorm(player.Center);
	}
}

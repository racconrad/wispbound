using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems;

namespace Wispbound.Content.Biomes
{
	public class HollowDeepBiome : ModBiome
	{
		public override int Music => MusicID.Eerie;
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
		public override string BestiaryIcon => "Terraria/Images/Item_56";
		public override string BackgroundPath => "Terraria/Images/MapBG14";

		public override bool IsBiomeActive(Player player) => AbyssArena.Contains(player);
	}
}

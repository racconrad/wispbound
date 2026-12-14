using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs
{
	public class SpiritSightBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			player.nightVision = true;
			player.GetCritChance(DamageClass.Generic) += 8f;
		}
	}
}

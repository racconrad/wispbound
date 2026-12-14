using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Common.Systems.Fae
{
	public class FaeBlessing : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			player.moveSpeed += 0.08f;
			player.GetModPlayer<ResonancePlayer>().reactionDamageMult += 0.05f;
		}
	}
}

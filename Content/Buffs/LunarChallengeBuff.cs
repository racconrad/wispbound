using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon;

namespace Wispbound.Content.Buffs;

// Waiting for a boss: it goes as soon as one arrives in its lunar version.
public class LunarChallengeBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.MoonLeech;

	public override void Update(Player player, ref int buffIndex) {
		if (player.whoAmI != Main.myPlayer || !LunarBountyNPC.LunarBossActive()) return;
		player.DelBuff(buffIndex);
		buffIndex--;
	}
}

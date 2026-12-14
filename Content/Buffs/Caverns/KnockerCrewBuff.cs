using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Caverns;

namespace Wispbound.Content.Buffs.Caverns;

public class KnockerCrewBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<KnockerCrewMiner>()] > 0)
			player.buffTime[buffIndex] = 18000;
		else
			player.DelBuff(buffIndex--);
	}
}

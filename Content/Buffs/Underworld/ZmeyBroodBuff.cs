using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Underworld;

namespace Wispbound.Content.Buffs.Underworld;

public class ZmeyBroodBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoTimeDisplay[Type] = true;
		Main.buffNoSave[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<ZmeyBrood>()] > 0) player.buffTime[buffIndex] = 18000;
		else player.DelBuff(buffIndex--);
	}
}

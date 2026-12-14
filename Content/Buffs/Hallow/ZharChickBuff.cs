using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Hallow;

namespace Wispbound.Content.Buffs.Hallow;

public class ZharChickBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<ZharChick>()] > 0) {
			player.buffTime[buffIndex] = 18000;
			return;
		}
		player.DelBuff(buffIndex);
		buffIndex--;
	}
}

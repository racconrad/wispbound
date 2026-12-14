using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Buffs.Sky;

public class SongbirdDuoBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<SongbirdDuo>()] > 0) {
			player.buffTime[buffIndex] = 18000;
			return;
		}
		player.DelBuff(buffIndex);
		buffIndex--;
	}
}

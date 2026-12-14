using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Crimson;

namespace Wispbound.Content.Buffs.Crimson;

public class UpirSwarmBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<UpirBatling>()] > 0) {
			player.buffTime[buffIndex] = 18000;
			return;
		}
		player.DelBuff(buffIndex);
		buffIndex--;
	}
}

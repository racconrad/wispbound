using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Geode;

namespace Wispbound.Content.Buffs.Geode;

public class StoneflowerBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<StoneflowerPetal>()] > 0) {
			player.buffTime[buffIndex] = 18000;
		}
		else {
			player.DelBuff(buffIndex);
			buffIndex--;
		}
	}
}

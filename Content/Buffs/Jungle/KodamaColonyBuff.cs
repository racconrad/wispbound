using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Jungle;

namespace Wispbound.Content.Buffs.Jungle;

public class KodamaColonyBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<KodamaSprite>()] > 0) {
			player.buffTime[buffIndex] = 18000;
			return;
		}
		player.DelBuff(buffIndex);
		buffIndex--;
	}
}

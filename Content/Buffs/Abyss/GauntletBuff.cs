using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Abyss;

namespace Wispbound.Content.Buffs.Abyss;

public class GauntletBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<GauntletMinion>()]
			+ player.ownedProjectileCounts[ModContent.ProjectileType<MoonGauntletMinion>()] > 0) {
			player.buffTime[buffIndex] = 18000;
		}
		else {
			player.DelBuff(buffIndex);
			buffIndex--;
		}
	}
}

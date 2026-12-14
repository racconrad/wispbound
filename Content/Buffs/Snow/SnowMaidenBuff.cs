using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Snow;

namespace Wispbound.Content.Buffs.Snow;

public class SnowMaidenBuff : ModBuff
{
	public override string Texture => "Wispbound/Content/Buffs/Fae/FrostFaeBuff";

	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<SpectralFae>()] > 0) {
			player.buffTime[buffIndex] = 18000;
			return;
		}
		player.DelBuff(buffIndex);
		buffIndex--;
	}
}

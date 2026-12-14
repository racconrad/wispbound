using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Mushroom;

namespace Wispbound.Content.Buffs.Mushroom;

public class RingSpriteBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<RingSprite>()] > 0) {
			player.buffTime[buffIndex] = 18000;
			return;
		}
		player.DelBuff(buffIndex);
		buffIndex--;
	}
}

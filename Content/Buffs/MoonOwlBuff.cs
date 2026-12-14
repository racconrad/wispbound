using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Buffs;

public class MoonOwlBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.NightOwl;

	public override void SetStaticDefaults() {
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		if (player.ownedProjectileCounts[ModContent.ProjectileType<MoonOwlMinion>()]
			+ player.ownedProjectileCounts[ModContent.ProjectileType<GreatOwlMinion>()] > 0) player.buffTime[buffIndex] = 18000;
		else {
			player.DelBuff(buffIndex);
			buffIndex--;
		}
	}
}

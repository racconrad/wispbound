using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Mounts;

namespace Wispbound.Content.Buffs;

public class OracleBookBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.buffNoTimeDisplay[Type] = true;
		Main.buffNoSave[Type] = true;
	}

	public override void Update(Player player, ref int buffIndex) {
		player.mount.SetMount(ModContent.MountType<OracleBook>(), player);
		player.buffTime[buffIndex] = 10;
	}
}

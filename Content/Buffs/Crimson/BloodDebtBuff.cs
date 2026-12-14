using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs.Crimson;

public class BloodDebtBuff : ModBuff
{
	public override void SetStaticDefaults() {
		Main.debuff[Type] = true;
		Main.buffNoSave[Type] = true;
	}
}

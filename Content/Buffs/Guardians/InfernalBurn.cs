using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs.Guardians;

public class InfernalBurn : ModBuff
{
	public override void SetStaticDefaults() {
		Main.debuff[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
		BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
	}
}

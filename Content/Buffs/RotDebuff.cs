using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs
{
	public class RotDebuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
		}
	}
}

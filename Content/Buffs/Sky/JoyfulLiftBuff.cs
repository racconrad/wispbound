using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.Buffs.Sky
{
	public class JoyfulLiftBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.GetModPlayer<IriyPlayer>().JoyfulLift = true;
		}
	}
}

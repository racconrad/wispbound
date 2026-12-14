using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents;

// Mothron's screech: no flying until it passes.
public class GroundedBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_32";

	public override void SetStaticDefaults() => Main.debuff[Type] = true;

	public override void Update(Player player, ref int buffIndex) {
		player.wingTime = 0f;
		player.rocketTime = 0;
	}
}

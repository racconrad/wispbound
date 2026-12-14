using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Buffs.Caverns;

public class Revealed : ModBuff
{
	public override void Update(NPC npc, ref int buffIndex) {
		if (!Main.dedServ)
			Lighting.AddLight(npc.Center, 0.68f, 0.42f, 0.13f);
	}
}

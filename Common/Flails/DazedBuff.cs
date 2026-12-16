using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Flails;

// A buff rather than a shove, so that it also holds when the server runs the creature.
public class DazedBuff : ModBuff
{
	public override string Texture => "Terraria/Images/Buff_" + BuffID.Confused;

	public override void SetStaticDefaults() => Main.debuff[Type] = true;

	public override void Update(NPC npc, ref int buffIndex) => npc.velocity.X *= 0.8f;
}

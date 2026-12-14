using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Ocean;

public class OceanStatusNPC : GlobalNPC
{
	public override bool InstancePerEntity => true;
	public int SinkTicks;

	public override void ResetEffects(NPC npc) {
		if (SinkTicks > 0)
			SinkTicks--;
	}

	public override void PostAI(NPC npc) {
		if (SinkTicks <= 0)
			return;
		if (!npc.boss) {
			npc.velocity.Y = MathHelper.Clamp(npc.velocity.Y + 0.42f, -4f, 10f);
			npc.velocity.X *= 0.92f;
		}
		if (!Main.dedServ && Main.rand.NextBool(4))
			Dust.NewDust(npc.position, npc.width, npc.height, DustID.Water, 0f, 1.4f);
	}

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (SinkTicks > 0 && (npc.wet || npc.velocity.Y >= 0f))
			modifiers.SourceDamage *= 1.15f;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Mushroom;

/// <summary>Tracks enemies slowed inside a player's Mushroom Fairy Ring.</summary>
public class FairyRingSlow : GlobalNPC
{
	public override bool InstancePerEntity => true;
	public int SlowTicks;

	public static void Apply(NPC npc, int ticks = 15) {
		FairyRingSlow state = npc.GetGlobalNPC<FairyRingSlow>();
		if (state.SlowTicks < ticks)
			state.SlowTicks = ticks;
	}

	public static bool IsSlowed(NPC npc) => npc.GetGlobalNPC<FairyRingSlow>().SlowTicks > 0;

	public override void PostAI(NPC npc) {
		if (SlowTicks <= 0)
			return;
		SlowTicks--;
		// Smoothly slow velocity without pushing enemies into tiles; lighter effect on bosses.
		float damp = npc.boss ? 0.94f : 0.83f;
		npc.velocity *= damp;

		if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(7)) {
			Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.MushroomTorch);
			d.noGravity = true;
			d.velocity *= 0.15f;
		}
	}
}

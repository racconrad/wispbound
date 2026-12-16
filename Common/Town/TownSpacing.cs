using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Town.Routines;
using Wispbound.Common.Config;

namespace Wispbound.Common.Town;

/// <summary>Two idle townsfolk standing inside each other: one of them walks away.</summary>
public class TownSpacing : GlobalNPC
{
	private const float Room = 20f;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => lateInstantiation && npc.townNPC && npc.type != NPCID.OldMan;

	public override void PostAI(NPC npc) {
		if (!WispboundWorldConfig.Now.TownBehaviour || Main.netMode == NetmodeID.MultiplayerClient || npc.ai[0] != 0f || npc.velocity.Y != 0f || !Free(npc)) return;
		foreach (NPC other in Main.ActiveNPCs) {
			// The one with the higher index moves, so they never chase each other.
			if (other.whoAmI >= npc.whoAmI || !other.townNPC || Math.Abs(other.Bottom.Y - npc.Bottom.Y) > 16f
				|| Math.Abs(other.Center.X - npc.Center.X) > Room) continue;
			npc.direction = other.Center.X <= npc.Center.X ? 1 : -1;
			// The game's own walking state, so it respects walls and doors.
			npc.ai[0] = 1f;
			npc.ai[1] = Main.rand.Next(40, 90);
			npc.netUpdate = true;
			return;
		}
	}

	private static bool Free(NPC npc) =>
		(!npc.TryGetGlobalNPC(out TownRoutine routine) || !routine.Busy) && !Neighbours.TalkedTo(npc);
}

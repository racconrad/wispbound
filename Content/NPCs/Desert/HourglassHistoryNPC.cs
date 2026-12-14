using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Desert;

/// <summary>Tracks a 2-second (120-tick) position ring buffer per NPC for the Hourglass weapon.</summary>
public class HourglassHistoryNPC : GlobalNPC
{
	public const int HistoryTicks = 120;

	private readonly Vector2[] history = new Vector2[HistoryTicks];
	private int head;
	private int count;

	public override bool InstancePerEntity => true;

	public override void PostAI(NPC npc) {
		history[head] = npc.position;
		head = (head + 1) % HistoryTicks;
		if (count < HistoryTicks)
			count++;
	}

	public static bool IsBoss(NPC npc) => npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type];

	public bool TryRewind(NPC npc, out Vector2 previousCenter) {
		previousCenter = npc.Center;
		if (count == 0 || IsBoss(npc) || npc.realLife >= 0)
			return false;

		int oldest = count < HistoryTicks ? 0 : head;
		Vector2 pastPosition = history[oldest];
		if (!npc.noTileCollide && Collision.SolidCollision(pastPosition, npc.width, npc.height))
			return false;

		npc.position = pastPosition;
		npc.velocity *= 0.25f;
		npc.netUpdate = true;

		// Re-anchor the ring buffer at the rewound spot so rapid repeat hits never snap the enemy forward.
		history[0] = pastPosition;
		head = 1;
		count = 1;
		return true;
	}
}

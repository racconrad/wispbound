using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Bosses;
using Wispbound.Content.NPCs.Boss;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vanilla.Bosses;

// While a boss makes its entrance, nothing around it can hurt a player. The server and every client count it from
// the same cue, so nothing needs syncing: hits on a player are decided by that player's own game.
public sealed class BossIntroGrace : GlobalNPC
{
	public const int Ticks = 150;
	private const float Range = 3000f;
	private bool seen;
	private int left;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && BossIntroTable.Has(entity);

	public override void PostAI(NPC npc) {
		if (left > 0) left--;
		// the Lanternist only arrives when it drops its disguise
		if (seen || npc.ModNPC is ElderWisp && (int)npc.ai[1] == 0) return;
		seen = true;
		// a boss already hurt is not arriving, nor is the head an Eater grows when it splits
		bool split = npc.type == NPCID.EaterofWorldsHead && NPC.AnyNPCs(NPCID.EaterofWorldsTail);
		if (npc.life >= npc.lifeMax * 0.99f && !split) left = Ticks;
	}

	public static bool Covers(Player player) {
		if (!WispboundWorldConfig.Now.BossGrace) return false;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.TryGetGlobalNPC(out BossIntroGrace grace) && grace.left > 0 && player.Distance(npc.Center) < Range)
				return true;
		return false;
	}
}

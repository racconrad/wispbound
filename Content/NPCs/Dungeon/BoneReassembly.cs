using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.NPCs.Dungeon;

/// <summary>Tracks enemies struck by Dungeon weapons so their bones reassemble as short-lived allies on death.</summary>
public class BoneReassembly : GlobalNPC
{
	public override bool InstancePerEntity => true;
	private int tagOwner = -1;
	private int tagStyle;
	private int tagDamage;
	private int tagTicks;
	private int bossHits;
	private bool raised;

	public static void Tag(NPC npc, Player owner, int style, int damage) {
		BoneReassembly state = npc.GetGlobalNPC<BoneReassembly>();
		state.tagOwner = owner.whoAmI;
		state.tagStyle = style;
		state.tagDamage = damage;
		state.tagTicks = 180;

		if (npc.life <= 0) {
			state.TryRaise(npc);
			return;
		}
		// Against bosses, every 8th hit chips off stray bones so the mechanic still participates.
		if (npc.boss && ++state.bossHits >= 8) {
			state.bossHits = 0;
			ReassembledBoneAlly.Spawn(owner, npc.Center, style, damage);
		}
	}

	public override void PostAI(NPC npc) {
		if (tagTicks > 0)
			tagTicks--;
	}

	public override void HitEffect(NPC npc, NPC.HitInfo hit) {
		if (npc.life <= 0)
			TryRaise(npc);
	}

	private void TryRaise(NPC npc) {
		if (raised || tagTicks <= 0 || tagOwner != Main.myPlayer || npc.SpawnedFromStatue)
			return;
		raised = true;
		tagTicks = 0;
		Player owner = Main.player[tagOwner];
		if (owner.active && !owner.dead)
			ReassembledBoneAlly.Spawn(owner, npc.Center, tagStyle, tagDamage);
	}
}

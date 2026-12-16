using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vanilla.Bosses.Golem;

/// <summary>
/// Once the head breaks free it becomes the one to kill: the body turns untouchable and every hit on the head
/// drains the body's life, so loot, the boss bar and the kill flag stay the game's own.
/// </summary>
public sealed class GolemPhases : GlobalNPC
{
	private int age;
	private bool held;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod) => !BossPatternNPC.Overhauled;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => npc.type is NPCID.Golem or NPCID.GolemHead
		or NPCID.GolemHeadFree or NPCID.GolemFistLeft or NPCID.GolemFistRight;

	internal static NPC Body => NPC.golemBoss >= 0 && NPC.golemBoss < Main.maxNPCs
		&& Main.npc[NPC.golemBoss] is { active: true, type: NPCID.Golem } body ? body : null;

	internal static bool HeadFree => Body != null && NPC.AnyNPCs(NPCID.GolemHeadFree);

	// Nothing of it can be hurt while it is still arriving.
	private static bool Arriving(NPC body) => body.GetGlobalNPC<GolemPhases>().age < BossIntroGrace.Ticks
		&& body.life >= body.lifeMax;

	public override void PostAI(NPC npc) {
		if (!WispboundWorldConfig.Now.BossAttacks) return;
		NPC body = npc.type == NPCID.Golem ? npc : Body;
		if (npc.type == NPCID.Golem)
			age++;
		if (body == null)
			return;
		if (Arriving(body)) {
			npc.dontTakeDamage = held = true;
			return;
		}
		if (held)
			npc.dontTakeDamage = held = false;
		if (npc.type == NPCID.GolemHeadFree) {
			npc.realLife = body.whoAmI;
			npc.dontTakeDamage = npc.immortal = false;
		}
		else if (npc.type == NPCID.Golem && HeadFree) {
			npc.dontTakeDamage = true;
			if (!Main.dedServ && Main.rand.NextBool(2)) {
				Dust fire = Dust.NewDustDirect(npc.Top + new Vector2(-30f, -6f), 60, 10, DustID.Torch, 0f, -3f, 80, default, 2.2f);
				fire.noGravity = true;
			}
		}
	}

	// The headless body smoulders.
	public override void DrawEffects(NPC npc, ref Color drawColor) {
		if (npc.type == NPCID.Golem && HeadFree)
			drawColor = Color.Lerp(drawColor, new Color(255, 110, 50), 0.4f);
	}
}

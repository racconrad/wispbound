using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.VanillaEvents;

// The eclipse's monsters each get a horror-film trick.
public class EclipseFoes : FoeMoves
{
	private const int Unseen = 150, Lunge = 50;

	protected override bool Fighting => Main.eclipse;

	protected override bool Knows(int type) => type is NPCID.Frankenstein or NPCID.Vampire or NPCID.VampireBat or NPCID.Psycho or NPCID.Mothron;

	protected override int Damage(NPC npc) => 45;

	protected override float Sight => 900f;

	protected override bool Begin(NPC npc, Player target) {
		switch (npc.type) {
			// Half dead, the monster goes wild.
			case NPCID.Frankenstein when npc.life < npc.lifeMax / 2:
				Haste = 900;
				npc.netUpdate = true;
				Clock = 900;
				return true;
			case NPCID.Psycho:
				State = Unseen;
				npc.netUpdate = true;
				Left = Unseen;
				Clock = 420;
				return true;
			case NPCID.Mothron:
				Announce(npc, 45, BossTell.Kind.Call);
				Left = 45;
				Clock = 600;
				return true;
			default:
				return false;
		}
	}

	protected override void Carry(NPC npc, int ticks) {
		Player target = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)];
		if (npc.type == NPCID.Psycho && ticks == Lunge) {
			Announce(npc, 20);
			Mark = BossPatternNPC.Toward(npc.Center, target.Center) * 9f;
		}
		else if (npc.type == NPCID.Psycho && ticks < Lunge - 20) {
			npc.velocity.X = Mark.X;
			npc.netUpdate |= ticks % 3 == 0;
		}
		else if (npc.type == NPCID.Mothron && ticks == 0)
			foreach (Player player in Main.ActivePlayers) {
				if (player.dead || player.Distance(npc.Center) > 700f) continue;
				if (Main.netMode == NetmodeID.SinglePlayer) player.AddBuff(ModContent.BuffType<GroundedBuff>(), 180);
				else NetMessage.SendData(MessageID.AddPlayerBuff, player.whoAmI, -1, null, player.whoAmI, ModContent.BuffType<GroundedBuff>(), 180);
			}
	}

	protected override void Show(NPC npc) {
		if (npc.type == NPCID.Frankenstein && Haste > 0 && !Main.dedServ && Haste % 5 == 0)
			Dust.NewDust(npc.position, npc.width, npc.height, DustID.Electric);
	}

	public override Color? GetAlpha(NPC npc, Color drawColor) => State > 0 && npc.type == NPCID.Psycho ? drawColor * 0.12f : null;

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (npc.type == NPCID.Frankenstein && Haste > 0) modifiers.SourceDamage *= 1.25f;
	}

	// The vampire drinks what it bites.
	public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) {
		if (npc.type is not (NPCID.Vampire or NPCID.VampireBat)) return;
		// shortcut: runs on the bitten client, so only single player and host see the heal, sync it if multiplayer matters
		int heal = System.Math.Min(npc.lifeMax - npc.life, npc.lifeMax / 5);
		if (heal <= 0) return;
		npc.life += heal;
		npc.HealEffect(heal);
	}
}

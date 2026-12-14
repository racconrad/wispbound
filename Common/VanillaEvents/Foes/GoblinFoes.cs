using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Events;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.VanillaEvents;

// The goblin army fights like a war band: the thief flanks, the warrior rallies, the archer keeps its distance.
public class GoblinFoes : FoeMoves
{
	internal const float Toughness = 1.2f;
	private const int Rally = 180;

	internal static bool Raiding => Main.invasionType == InvasionID.GoblinArmy && Main.invasionSize > 0;

	protected override bool Fighting => Raiding;

	protected override bool Knows(int type) => type is NPCID.GoblinPeon or NPCID.GoblinThief or NPCID.GoblinWarrior
		or NPCID.GoblinSorcerer or NPCID.GoblinArcher or NPCID.GoblinSummoner or NPCID.ChaosBall or NPCID.ShadowFlameApparition;

	// The summoner only comes in hardmode, and hits like it.
	protected override int Damage(NPC npc) => npc.type == NPCID.GoblinSummoner ? 25 : 9;

	public override void SetDefaults(NPC npc) {
		npc.lifeMax = (int)(npc.lifeMax * Toughness);
		npc.damage = (int)(npc.damage * Toughness);
	}

	protected override bool Begin(NPC npc, Player target) {
		Vector2 toward = Toward(npc.Center, target.Center);
		float away = Math.Abs(target.Center.X - npc.Center.X);
		switch (npc.type) {
			case NPCID.GoblinThief: {
				// Gone in smoke, back at your shoulder.
				Vector2 behind = target.Center - new Vector2(target.direction * 70f, 0f) - npc.Size / 2f;
				if (away is < 100f or > 450f || Collision.SolidCollision(behind, npc.width, npc.height)) return false;
				Vanish(npc);
				npc.position = behind;
				State = 20;
				npc.netUpdate = true;
				Clock = 360;
				return true;
			}
			case NPCID.GoblinWarrior:
				Announce(npc, 30, BossTell.Kind.Call);
				foreach (NPC ally in Main.ActiveNPCs) {
					if (ally.Distance(npc.Center) > 400f || !ally.TryGetGlobalNPC(out GoblinFoes crew)) continue;
					crew.Haste = Rally;
					ally.netUpdate = true;
				}
				Clock = 600;
				return true;
			case NPCID.GoblinArcher:
				// A hop away, then one quick arrow.
				npc.velocity = new Vector2(-Math.Sign(toward.X) * 6f, -5f);
				npc.netUpdate = true;
				Shot(npc, ProjectileID.WoodenArrowHostile, npc.Center, toward * 13f, 24);
				Clock = 300;
				return true;
			case NPCID.GoblinSorcerer:
				for (int side = -1; side <= 1; side += 2)
					Shot(npc, ProjectileID.DD2DarkMageBolt, npc.Center + new Vector2(side * 44f, -30f), -Vector2.UnitY, 45, Flight.Homing);
				Clock = 420;
				return true;
			case NPCID.GoblinSummoner:
				// Shadowflame spouting from the ground around whoever it hunts.
				for (int i = 0; i < 4; i++) {
					Vector2 mouth = Ground(target.Center + new Vector2((i - 1.5f) * 46f + Main.rand.NextFloat(-18f, 18f), 0f));
					Shot(npc, ProjectileID.ShadowFlame, mouth - new Vector2(0f, 8f), -Vector2.UnitY * 7f, 40 + i * 9);
				}
				Clock = 330;
				return true;
			default:
				return false;
		}
	}

	protected override void Show(NPC npc) {
		if (npc.type == NPCID.GoblinThief && State > 0 && State % 4 == 0) Vanish(npc, 4);
		if (Haste > 0 && !Main.dedServ && Haste % 6 == 0) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Torch);
	}
}

// Goblin arrows are not goblins: their own bonus, only while the army is here.
public class GoblinArrows : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) =>
		projectile.type == ProjectileID.WoodenArrowHostile;

	public override void ModifyHitPlayer(Projectile projectile, Player target, ref Player.HurtModifiers modifiers) {
		if (GoblinFoes.Raiding) modifiers.SourceDamage *= GoblinFoes.Toughness;
	}
}

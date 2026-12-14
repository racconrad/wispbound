using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Common.Vanilla.Dungeon;

/// <summary>A second attack for the dungeon's casters and bones, on top of their vanilla behaviour.</summary>
public class DungeonFoeAttacks : GlobalNPC
{
	private const float Range = 620f;
	private int timer;
	private bool leaping;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => Kind(npc.type) != Attack.None;

	private enum Attack { None, Converge, Embers, Hands, Soul, Lob, Slam }

	private static Attack Kind(int type) => type switch {
		NPCID.DarkCaster => Attack.Converge,
		NPCID.DiabolistRed or NPCID.DiabolistWhite => Attack.Embers,
		NPCID.Necromancer or NPCID.NecromancerArmored => Attack.Hands,
		NPCID.RaggedCaster or NPCID.RaggedCasterOpenCoat => Attack.Soul,
		NPCID.AngryBones or NPCID.AngryBonesBig or NPCID.AngryBonesBigMuscle or NPCID.AngryBonesBigHelmet => Attack.Lob,
		>= NPCID.RustyArmoredBonesAxe and <= NPCID.HellArmoredBonesSword => Attack.Slam,
		_ => Attack.None,
	};

	public override void PostAI(NPC npc) {
		if (Main.netMode == NetmodeID.MultiplayerClient || !npc.HasValidTarget)
			return;

		if (leaping) {
			if (npc.velocity.Y == 0f) {
				leaping = false;
				GroundHex.Spawn(npc, npc.Bottom, GroundHex.Quake, 35, delay: 1);
			}
			return;
		}

		Player target = Main.player[npc.target];
		Attack attack = Kind(npc.type);
		if (++timer < (attack == Attack.Lob ? 240 : 320))
			return;
		float reach = attack == Attack.Slam ? 220f : Range;
		if (Vector2.Distance(npc.Center, target.Center) > reach || !Collision.CanHitLine(npc.position, npc.width, npc.height,
			target.position, target.width, target.height))
			return;
		timer = Main.rand.Next(60);
		Use(npc, target, attack);
	}

	private void Use(NPC npc, Player target, Attack attack) {
		switch (attack) {
			case Attack.Converge:
				for (int i = 0; i < 4; i++)
					ConvergingBone.Spawn(npc, target.Center, MathHelper.PiOver4 + MathHelper.PiOver2 * i, 18);
				break;
			case Attack.Embers:
				for (int i = -1; i <= 1; i++)
					GroundHex.Spawn(npc, GroundHex.FloorBelow(target.Center + new Vector2(i * 96f, 0f)), GroundHex.Ember, 35, delay: 60);
				break;
			case Attack.Hands:
				GroundHex.Spawn(npc, GroundHex.FloorBelow(target.Center), GroundHex.Hand, 35, delay: 50);
				break;
			case Attack.Soul:
				Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 4f,
					ModContent.ProjectileType<SplittingSoul>(), 30, 2f, Main.myPlayer, npc.target);
				break;
			case Attack.Lob:
				Vector2 lob = new((target.Center.X - npc.Center.X) / 45f, -7f);
				Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Top, lob, ProjectileID.SkeletonBone, 14, 2f, Main.myPlayer);
				break;
			case Attack.Slam when npc.velocity.Y == 0f:
				npc.velocity = new Vector2(npc.direction * 3f, -8f);
				npc.netUpdate = true;
				leaping = true;
				break;
		}
	}
}

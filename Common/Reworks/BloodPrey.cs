using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Vanilla.Bosses;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Reworks;

/// <summary>The price of better blood moon weapons: what drops them is tougher, and the two big ones spit rings
/// and volleys of blood.</summary>
public class BloodPrey : GlobalNPC
{
	private int clock = 240;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type is NPCID.BloodNautilus or NPCID.GoblinShark
		or NPCID.BloodEelHead or NPCID.BloodEelBody or NPCID.BloodEelTail or NPCID.EyeballFlyingFish or NPCID.ZombieMerman or NPCID.Clown;

	public override void SetDefaults(NPC entity) {
		if (!WispboundWorldConfig.Now.BloodWeapons) return;
		entity.lifeMax = (int)(entity.lifeMax * 1.35f);
		entity.damage = (int)(entity.damage * 1.15f);
	}

	public override void PostAI(NPC npc) {
		bool nautilus = npc.type == NPCID.BloodNautilus;
		if (!nautilus && npc.type != NPCID.GoblinShark) return;
		if (!WispboundWorldConfig.Now.BloodWeapons || Main.netMode == NetmodeID.MultiplayerClient || --clock > 0 || !npc.HasValidTarget) return;
		// Never on top of the whirlpool.
		if (nautilus && npc.GetGlobalNPC<VanillaEvents.BloodFoes>().Busy) return;
		Player target = Main.player[npc.target];
		if (npc.Distance(target.Center) > 900f) return;
		clock = nautilus ? 300 : 360;
		BossPatternNPC.Tell(npc, 45, BossTell.Kind.Call);
		int count = nautilus ? 10 : 3, damage = nautilus ? 22 : 18;
		Vector2 aim = npc.DirectionTo(target.Center);
		for (int i = 0; i < count; i++) {
			Vector2 way = nautilus ? aim.RotatedBy(i * MathHelper.TwoPi / count) : aim.RotatedBy((i - 1) * 0.25f);
			Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, way * 6f, ProjectileID.BloodNautilusShot, damage, 1f, Main.myPlayer);
		}
	}
}

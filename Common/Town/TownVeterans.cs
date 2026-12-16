using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Town;

/// <summary>In hardmode the townsfolk hold their own: they hit harder and more often, their shots carry further,
/// and they are much harder to kill. The stronger the world has grown, the more so.</summary>
public class TownVeterans : GlobalNPC
{
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && entity.townNPC;

	internal static bool On => Main.hardMode && WispboundWorldConfig.Now.TownStrength;

	// Mechanical bosses, Plantera and the Golem each add a step.
	private static int Steps => (NPC.downedMechBossAny ? 1 : 0) + (NPC.downedPlantBoss ? 1 : 0) + (NPC.downedGolemBoss ? 1 : 0);

	public override void TownNPCAttackStrength(NPC npc, ref int damage, ref float knockback) {
		if (!On) return;
		damage = (int)(damage * (1.5f + 0.25f * Steps));
		knockback *= 1.25f;
	}

	public override void TownNPCAttackCooldown(NPC npc, ref int cooldown, ref int randExtraCooldown) {
		if (!On) return;
		cooldown = (int)(cooldown * 0.65f);
		randExtraCooldown = (int)(randExtraCooldown * 0.65f);
	}

	public override void TownNPCAttackProjSpeed(NPC npc, ref float multiplier, ref float gravityCorrection, ref float randomOffset) {
		if (On) multiplier *= 1.25f;
	}

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (On) modifiers.FinalDamage *= 0.6f - 0.05f * Steps;
	}

	public override void UpdateLifeRegen(NPC npc, ref int damage) {
		if (On) npc.lifeRegen += 4 + 2 * Steps;
	}
}

// Their shots go through one more and leave a trace of light behind.
public class TownVeteranShot : GlobalProjectile
{
	private bool veteran;

	public override bool InstancePerEntity => true;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (!TownVeterans.On || source is not EntitySource_Parent { Entity: NPC { townNPC: true } }) return;
		veteran = true;
		if (projectile.penetrate < 1) return;
		projectile.penetrate++;
		projectile.usesLocalNPCImmunity = true;
		projectile.localNPCHitCooldown = 15;
	}

	public override void PostAI(Projectile projectile) {
		if (veteran && !Main.dedServ && Main.rand.NextBool(3))
			Dust.NewDustPerfect(projectile.Center, DustID.GoldFlame, projectile.velocity * 0.1f, 80, default(Color), 0.9f).noGravity = true;
	}
}

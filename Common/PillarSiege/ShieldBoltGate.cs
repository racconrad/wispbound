using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.PillarSiege;

/// <summary>A death only wears the shield down while someone is there to fight that pillar.</summary>
public class ShieldBoltGate : GlobalProjectile
{
	private bool judged;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ProjectileID.TowerDamageBolt;

	public override bool PreAI(Projectile projectile) {
		if (judged || !WispboundWorldConfig.Now.PillarSiege) return true;
		judged = true;
		int pillar = (int)projectile.ai[0];
		if (pillar < 0 || pillar >= Main.maxNPCs || PillarRules.Contested(Main.npc[pillar].Center)) return true;
		// Not Kill(): the bolt must vanish without ever reaching the shield.
		projectile.active = false;
		return false;
	}
}

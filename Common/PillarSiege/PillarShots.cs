using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.PillarSiege;

/// <summary>Whatever a pillar soldier fires hits harder too.</summary>
public class PillarShots : GlobalProjectile
{
	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (WispboundWorldConfig.Now.PillarSiege && projectile.hostile && source is EntitySource_Parent { Entity: NPC npc } && PillarRules.IsSoldier(npc.type))
			projectile.damage = (int)(projectile.damage * PillarRules.Damage);
	}
}

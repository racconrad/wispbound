using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Wispbound.Common.DeathRecap;

// Who fired a shot, kept while the shooter may already be gone.
public class DeathRecapProjectile : GlobalProjectile
{
	public override bool InstancePerEntity => true;

	internal string Shooter;

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (source is EntitySource_Parent { Entity: NPC npc }) Shooter = npc.FullName;
	}
}

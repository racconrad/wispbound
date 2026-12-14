using Terraria;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.GlobalNPCs;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.GlobalProjectiles;

/// <summary>Dungeon shots set their own damage, so the dungeon boost has to reach them when they are fired.</summary>
public class DungeonShots : GlobalProjectile
{
	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (projectile.hostile && source is EntitySource_Parent { Entity: NPC npc } && DungeonFoes.Is(npc))
			projectile.damage = (int)(projectile.damage * DungeonFoes.DamageBoost);
	}

	// Thrown bones are grey on grey in the dungeon.
	public override bool PreDraw(Projectile projectile, ref Color lightColor) {
		if (projectile.type == ProjectileID.SkeletonBone && projectile.hostile && Main.LocalPlayer.ZoneDungeon) {
			DangerGlow.Halo(projectile.Center, new Color(255, 200, 120), 40f);
			lightColor = Color.White;
		}
		return true;
	}
}

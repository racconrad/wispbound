using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Events;
using Wispbound.Content.NPCs.Fae.Unseelie;
using Wispbound.Content.Projectiles;
using Wispbound.Content.Projectiles.Boss;
using Wispbound.Content.Projectiles.Corruption;
using Wispbound.Content.Projectiles.Hallow;
using Wispbound.Content.Projectiles.Jungle;
using Wispbound.Content.Projectiles.Sky;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalProjectiles;

// Enemy shots that are thrown or fired stop at walls. What is not listed keeps crossing them on purpose:
// ghosts, boss body parts, things erupting from the ground, area patterns and weapons that fly back.
public class SolidShots : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) => projectile.ModProjectile is
		BossDart or WhirlFlame or LanternSkull or
		HuntArrow or SeizureNet or
		ChoirBell or ChoirFeather or JoyNoteProj or SorrowDirgeProj or SorrowTearProj or SorrowBellProj or
		SirenSongWave or
		KodamaHostilePulse or LikhoGlanceBolt or MoltedPlume or VoidOrb or EmberFaeTrail;

	// Many patterns are born inside terrain (a ring around a player in a tunnel), so a shot turns solid
	// only once it is moving in open air.
	public override void PostAI(Projectile projectile) {
		if (!projectile.tileCollide && projectile.hostile && projectile.velocity != Microsoft.Xna.Framework.Vector2.Zero
			&& projectile.ModProjectile.ShouldUpdatePosition()
			&& !Collision.SolidCollision(projectile.position, projectile.width, projectile.height))
			projectile.tileCollide = true;
	}
}

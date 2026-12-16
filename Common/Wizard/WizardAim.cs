using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

// Everything fired, by either side, leaves 15 degrees clockwise of where it was aimed: always the same, so it can be learned.
// Runs where the shot is born, before it is sent to anyone else.
// shortcut: beams that steer or place themselves every tick stay true; rotate in their AI if that ever matters.
public class WizardAim : GlobalProjectile
{
	internal static readonly float Offset = MathHelper.ToRadians(15f);

	public override void OnSpawn(Projectile projectile, IEntitySource source) {
		if (!WizardWorld.On || !Aimed(projectile, source)) return;
		projectile.velocity = projectile.velocity.RotatedBy(Offset);
	}

	private static bool Aimed(Projectile projectile, IEntitySource source) {
		// Creatures and bosses. What their own shots spawn afterwards already flies crooked.
		if (source is EntitySource_Parent { Entity: NPC }) return true;
		if (!projectile.friendly || projectile.owner != Main.myPlayer) return false;
		if (source is EntitySource_ItemUse) return true;
		// Held guns, minions and sentries fire their own shots, so those count as the player's too.
		return source is EntitySource_Parent { Entity: Projectile holder } && (holder.minion || holder.sentry
			|| holder.aiStyle == ProjAIStyleID.HeldProjectile || Main.player[projectile.owner].heldProj == holder.whoAmI);
	}
}

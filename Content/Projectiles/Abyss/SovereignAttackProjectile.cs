using Microsoft.Xna.Framework;

namespace Wispbound.Content.Projectiles.Abyss
{
	// Code-only attack: the vanilla blank texture is a stand-in, everything visible is particles.
	public abstract class SovereignAttackProjectile : SovereignHazard
	{
		public override string Texture => "Terraria/Images/Projectile_0";

		public override bool PreDraw(ref Color lightColor) => false;
	}
}

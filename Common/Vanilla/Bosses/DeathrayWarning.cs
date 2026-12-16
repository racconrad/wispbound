using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Vanilla.Bosses;

// Moon Lord's death ray appears already burning and then sweeps: this marks where the sweep will stop.
public sealed class DeathrayWarning : GlobalProjectile
{
	// vanilla ends the ray by this count, and turns it by ai[0] every tick
	private const float Lifetime = 180f;
	// The mark goes once the sweep is nearly there.
	private const int Gone = 20;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ProjectileID.PhantasmalDeathray;

	public override bool PreDraw(Projectile ray, ref Color lightColor) {
		float ticks = Lifetime - ray.localAI[0];
		if (ticks <= Gone) return true;
		Vector2 end = ray.velocity.SafeNormalize(Vector2.UnitY).RotatedBy(ray.ai[0] * ticks);
		Color color = new Color(90, 240, 210) * 0.75f;
		// A dotted trail of small squares: it can never be taken for the ray itself.
		for (float d = 120f; d < 2400f; d += 64f) {
			Vector2 at = ray.Center + end * d - Main.screenPosition;
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X - 3, (int)at.Y - 3, 6, 6), new Rectangle(0, 0, 1, 1), color);
		}
		return true;
	}
}

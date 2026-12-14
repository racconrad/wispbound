using Microsoft.Xna.Framework;

namespace Wispbound.Common.Vfx.Kit.World;

public sealed partial class WorldParticle
{
	private void Impact(bool hitX, bool hitY, Vector2 correction) {
		Vector2 normal = Vector2.Normalize(correction);
		Vector2 tangent = new Vector2(-normal.Y, normal.X);
		if (material == ParticleMaterial.Ice) {
			Time = Lifetime;
			if (fragment) {
				new WorldParticle(Position, normal * 1.7f - tangent * 0.9f, DrawColor, material, size * 0.6f, 18, false).Emit();
				new WorldParticle(Position, normal * 1.7f + tangent * 0.9f, DrawColor, material, size * 0.6f, 18, false).Emit();
			}
			return;
		}
		if (material == ParticleMaterial.Drop) { Splash(normal); return; }
		if (material == ParticleMaterial.Ember || ++bounces >= 3 || Velocity.LengthSquared() < 0.5f) {
			resting = true;
			Velocity = Vector2.Zero;
			return;
		}
		Velocity = new Vector2(hitX ? -Velocity.X * 0.42f : Velocity.X * 0.7f,
			hitY ? -Velocity.Y * 0.42f : Velocity.Y * 0.7f);
	}

	private void Splash(Vector2 normal) {
		Vector2 tangent = new Vector2(-normal.Y, normal.X);
		resting = true;
		Velocity = Vector2.Zero;
		if (!fragment) return;
		new WorldParticle(Position, normal * 1.1f - tangent * 1.1f, DrawColor, ParticleMaterial.Drop, size * 0.5f, 10, false).Emit();
		new WorldParticle(Position, normal * 0.8f + tangent * 1.1f, DrawColor, ParticleMaterial.Drop, size * 0.5f, 10, false).Emit();
	}
}

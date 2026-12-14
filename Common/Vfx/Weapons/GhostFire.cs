using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx.Weapons;

// The Lanternist's own fire, reused by the weapons it drops.
internal static class GhostFire
{
	public static readonly Color Teal = new(120, 245, 240);
	public static readonly Color Violet = new(170, 120, 255);

	public static void Flame(Vector2 position, Vector2 velocity, bool violet = false) =>
		WispFlame.Emit(position, velocity, violet ? Violet : Teal, 0.9f, 1, 2f);

	public static void Burst(Vector2 position) {
		for (int i = 0; i < 8; i++)
			WispFlame.Emit(position, Main.rand.NextVector2CircularEdge(2.5f, 2.5f), i % 3 == 0 ? Violet : Teal, 1f, 1, 4f);
		new RingParticle(position, Teal, 6f, 44f, 16).Emit();
	}

	public static void Ring(Vector2 position) => new RingParticle(position, Teal, 8f, 40f, 16).Emit();
}

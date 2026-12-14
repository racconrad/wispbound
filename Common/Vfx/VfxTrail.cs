using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx;

internal struct VfxTrail
{
	public const int Length = 10;

	[InlineArray(Length)]
	private struct Samples { private Vector2 first; }

	private Samples positions;
	private int count;
	private int next;

	public int Count => count;

	public Vector2 Sample(int stepsBack) => positions[(next + Length - 1 - stepsBack) % Length];

	public void Reset() => count = next = 0;

	public void Record(Vector2 center) {
		// Stationary samples are kept on purpose: they flush the old tail within Length ticks.
		if (count > 0 && Vector2.DistanceSquared(center, positions[(next + Length - 1) % Length]) > 128f * 128f)
			Reset();

		positions[next] = center;
		next = (next + 1) % Length;
		if (count < Length) count++;
	}

	public void Draw(SpriteBatch batch, Vector2 center, Vector2 screen, Color color, float size, float strength) {
		Vector2 to = center;
		float weight = 1f;
		int max = count < 6 ? count : 6;

		for (int i = 1; i <= max; i++) {
			Vector2 from = positions[(next + Length - i) % Length];
			Vector2 step = from - to;
			float distance = step.Length();
			if (distance > 128f) break;
			if (distance < 2f) continue;

			VfxArt.Flare(batch, (to + from) * 0.5f - screen, color, step.ToRotation(),
				new Vector2(distance * 2.3f + size * weight, size * weight * 0.7f), strength * weight);
			to = from;
			weight *= 0.77f;
		}
	}
}

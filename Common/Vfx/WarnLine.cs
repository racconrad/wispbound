using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx;

// Attack guide lines, screen coordinates. Two kinds:
//   Laser - projectiles: draws nothing on purpose; the attack itself is the warning.
//   Lane  - for dashes and rushes: a translucent corridor that rolls out along the path and rolls back up before the hit.
// (The third kind, a sound or visual cue with no line, is BossTell and each boss's own wind-up.)
// Callers do not track time, so each line is recognised by its call site and origin; its age starts when it first shows.
internal enum WarnStyle { Laser, Lane }

internal static class WarnLine
{
	private const int IntroTicks = 16;
	private sealed class Beam { public Vector2 Origin; public ulong First, Last; }
	private static readonly Dictionary<int, List<Beam>> Beams = new();

	private static float EaseOutBack(float x) {
		const float c1 = 1.70158f, c3 = c1 + 1f;
		return 1f + c3 * MathF.Pow(x - 1f, 3f) + c1 * MathF.Pow(x - 1f, 2f);
	}

	private static float AgeOf(int site, Vector2 world) {
		ulong now = Main.GameUpdateCount;
		if (!Beams.TryGetValue(site, out List<Beam> list)) Beams[site] = list = new List<Beam>();
		list.RemoveAll(b => now - b.Last > 4);
		Beam found = null;
		float best = 150f * 150f;
		foreach (Beam beam in list) {
			float d = Vector2.DistanceSquared(beam.Origin, world);
			if (d < best) { best = d; found = beam; }
		}
		if (found == null) list.Add(found = new Beam { First = now });
		found.Origin = world;
		found.Last = now;
		return now - found.First;
	}

	public static void Draw(SpriteBatch batch, Vector2 from, Vector2 to, Color color, float progress, WarnStyle style = WarnStyle.Laser,
		[CallerFilePath] string file = "", [CallerLineNumber] int line = 0) {
		Vector2 span = to - from;
		float length = span.Length();
		if (length < 8f || progress <= 0f) return;
		float age = AgeOf(file.GetHashCode() * 31 + line, from + Main.screenPosition);
		Vector2 direction = span / length;
		float strength = MathHelper.Clamp(progress, 0f, 1f);
		// out: it leaves just before the attack does
		float leave = 1f - MathHelper.SmoothStep(0f, 1f, (strength - 0.88f) / 0.12f);
		// Projectiles carry no guide line (design rule): only dashes get their lane.
		if (style == WarnStyle.Lane) Lane(batch, from, direction, length, color, strength, age, leave);
	}

	// A corridor the width of a body: it rolls out from the attacker like a track being laid, slides light along itself,
	// then rolls back up from the attacker's end as the dash begins.
	private static void Lane(SpriteBatch batch, Vector2 from, Vector2 direction, float length, Color color, float strength, float age, float leave) {
		float roll = EaseOutBack(MathHelper.Clamp(age / IntroTicks, 0f, 1f));
		float tail = (1f - leave) * length;
		float head = length * roll;
		if (head - tail < 4f) return;
		Vector2 a = from + direction * tail, b = from + direction * head;
		Vector2 side = direction.RotatedBy(MathHelper.PiOver2) * (10f + 6f * strength);
		VfxArt.Beam(batch, a, b, color, (10f + 6f * strength) * 2f, 0.1f + 0.08f * strength);
		VfxArt.Line(batch, a + side, b + side, color, 2f, 0.45f);
		VfxArt.Line(batch, a - side, b - side, color, 2f, 0.45f);
		float time = Main.GlobalTimeWrappedHourly;
		for (int i = 0; i < 3; i++) {
			float u = tail + ((time * (0.6f + strength) + i / 3f) % 1f) * (head - tail);
			VfxArt.Line(batch, from + direction * u, from + direction * Math.Min(head, u + 24f), color, 3f, 0.35f);
		}
	}
}

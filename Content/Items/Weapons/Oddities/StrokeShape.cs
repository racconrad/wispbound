using System;
using System.Collections.Generic;

namespace Wispbound.Content.Items.Weapons.Oddities;

public enum Shape { Scribble, Circle, Line, Zigzag, Triangle, Square, Star, Spiral }

// Tells what a drawn stroke is meant to be. Pure on purpose: the points are just numbers.
public static class StrokeShape
{
	private static float Dist((float X, float Y) a, (float X, float Y) b) => MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

	public static float Length(IReadOnlyList<(float X, float Y)> p) {
		float length = 0f;
		for (int i = 1; i < p.Count; i++) length += Dist(p[i - 1], p[i]);
		return length;
	}

	public static (float X, float Y, float Radius) Centre(IReadOnlyList<(float X, float Y)> p) {
		float x = 0f, y = 0f;
		foreach ((float px, float py) in p) (x, y) = (x + px, y + py);
		(x, y) = (x / p.Count, y / p.Count);
		float radius = 0f;
		foreach (var point in p) radius += Dist(point, (x, y));
		return (x, y, radius / p.Count);
	}

	// How far the radii stray from their mean, as a share of it: 0 is a perfect circle.
	public static float Roundness(IReadOnlyList<(float X, float Y)> p) {
		var (cx, cy, mean) = Centre(p);
		float spread = 0f;
		foreach (var point in p) spread += MathF.Pow(Dist(point, (cx, cy)) - mean, 2);
		return MathF.Sqrt(spread / p.Count) / mean;
	}

	private static float Wrap(float angle) => angle > MathF.PI ? angle - MathF.Tau : angle < -MathF.PI ? angle + MathF.Tau : angle;

	// The bend of the stroke at each point, looking `k` points either way. A closed stroke wraps round.
	private static float[] Bends(IReadOnlyList<(float X, float Y)> p, int k, bool closed) {
		int n = p.Count;
		var bends = new float[n];
		for (int i = 0; i < n; i++) {
			int a = closed ? (i - k + n) % n : i - k, b = closed ? (i + k) % n : i + k;
			if (a < 0 || b >= n) continue;
			float before = MathF.Atan2(p[i].Y - p[a].Y, p[i].X - p[a].X), after = MathF.Atan2(p[b].Y - p[i].Y, p[b].X - p[i].X);
			bends[i] = Wrap(after - before);
		}
		return bends;
	}

	// The sharp bends: the points where the bend tops everything within `k` points of it.
	private static List<float> Corners(float[] bends, int k, bool closed, float least) {
		var corners = new List<float>();
		int n = bends.Length;
		for (int i = 0; i < n; i++) {
			float mine = MathF.Abs(bends[i]);
			if (mine < least) continue;
			bool top = true;
			for (int d = -k; d <= k && top; d++) {
				int j = closed ? ((i + d) % n + n) % n : i + d;
				if (d != 0 && j >= 0 && j < n && (MathF.Abs(bends[j]) > mine || MathF.Abs(bends[j]) == mine && d < 0)) top = false;
			}
			if (top) corners.Add(mine);
		}
		return corners;
	}

	public static Shape Classify(IReadOnlyList<(float X, float Y)> p) {
		if (p.Count < 8) return Shape.Scribble;
		float length = Length(p), chord = Dist(p[0], p[^1]);
		if (length < 70f) return Shape.Scribble;
		if (chord / length > 0.9f) return Shape.Line;
		bool closed = chord / length < 0.25f;
		int k = Math.Max(2, p.Count / 12);
		var bends = Bends(p, k, closed);
		// Round and round: more than a turn and a third of heading change.
		float turned = 0f;
		for (int i = k; i < p.Count; i += k) {
			if (i + k >= p.Count) break;
			turned += Wrap(MathF.Atan2(p[i + k].Y - p[i].Y, p[i + k].X - p[i].X) - MathF.Atan2(p[i].Y - p[i - k].Y, p[i].X - p[i - k].X));
		}
		var corners = Corners(bends, k, closed, 1.0f);
		float mean = Centre(p).Radius;
		int sharp = corners.FindAll(c => c > 2.2f).Count;
		if (closed && mean >= 14f && sharp >= 4) return Shape.Star;
		if (MathF.Abs(turned) > 7.5f && corners.Count < 3) return Shape.Spiral;
		if (closed && mean >= 14f) {
			if (corners.Count == 4) return Shape.Square;
			if (corners.Count == 3) return Shape.Triangle;
			if (corners.Count == 0 && Roundness(p) < 0.3f) return Shape.Circle;
		}
		return !closed && corners.FindAll(c => c > 1.75f).Count >= 2 && chord / length < 0.75f ? Shape.Zigzag : Shape.Scribble;
	}
}

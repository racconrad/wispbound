using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Luminance.Core.Graphics;

namespace Wispbound.Common.Vfx.Kit;

// Global hooks use the queued pixelation pass; entity renderers can call RenderPixelated directly.
public static partial class VfxTrails
{
	private sealed class Slot
	{
		public readonly List<Vector2> Points = new(12);
		public Color Primary;
		public Color Secondary;
		public float Width;
		public float Opacity;
		public TrailShape Shape;
	}
	public enum TrailShape : byte { Taper, Plume, Blade, Bolt, Collapse }

	private const int ProjCap = 64;
	private const int NpcCap = 16;
	private static readonly Slot[] ProjSlots = CreatePool(ProjCap);
	private static readonly Slot[] NpcSlots = CreatePool(NpcCap);
	private static int projCount;
	private static int npcCount;
	private static bool projScheduled;
	private static bool npcScheduled;

	private static readonly Action FlushProjAction = FlushProjectiles;
	private static readonly Action FlushNpcAction = FlushNpcs;
	private static readonly PrimitiveSettings.VertexWidthFunction WidthFn = EvalWidth;
	private static readonly PrimitiveSettings.VertexColorFunction ColorFn = EvalColor;

	private static readonly PrimitiveSettings Smooth = new(WidthFn, ColorFn, Smoothen: true, Pixelate: true);
	private static readonly PrimitiveSettings Angular = new(WidthFn, ColorFn, Smoothen: false, Pixelate: true);
	private static Color activePrimary, activeSecondary;
	private static float activeWidth, activeOpacity;
	private static TrailShape activeShape;
	private static Slot[] CreatePool(int cap) {
		var arr = new Slot[cap];
		for (int i = 0; i < cap; i++) arr[i] = new Slot();
		return arr;
	}

	public static void Clear() {
		projCount = npcCount = 0;
		projScheduled = npcScheduled = false;
	}

	internal static void QueueProjectile(Vector2 head, in VfxTrail trail, Color primary, Color secondary,
		float width, float opacity, TrailShape shape = TrailShape.Taper) {
		if (Main.dedServ || projCount >= ProjCap || trail.Count < 2 || !VfxArt.Visible(head, 260f)) return;
		Slot s = ProjSlots[projCount];
		if (!FillPoints(s.Points, head, trail)) return;
		s.Primary = primary;
		s.Secondary = secondary;
		s.Width = width;
		s.Opacity = opacity;
		s.Shape = shape;
		projCount++;
		if (!projScheduled) {
			projScheduled = true;
			PrimitivePixelationSystem.RenderToPrimsNextFrame(FlushProjAction, PixelationPrimitiveLayer.BeforeProjectiles);
		}
	}

	internal static void QueueNpc(Vector2 head, in VfxTrail trail, Color primary, Color secondary,
		float width, float opacity, TrailShape shape = TrailShape.Taper) {
		if (Main.dedServ || npcCount >= NpcCap || trail.Count < 2 || !VfxArt.Visible(head, 260f)) return;
		Slot s = NpcSlots[npcCount];
		if (!FillPoints(s.Points, head, trail)) return;
		s.Primary = primary;
		s.Secondary = secondary;
		s.Width = width;
		s.Opacity = opacity;
		s.Shape = shape;
		npcCount++;
		if (!npcScheduled) {
			npcScheduled = true;
			PrimitivePixelationSystem.RenderToPrimsNextFrame(FlushNpcAction, PixelationPrimitiveLayer.BeforeNPCs);
		}
	}

	// Direct helper for ModProjectile / ModNPC classes implementing IPixelatedPrimitiveRenderer.
	public static void RenderPixelated(List<Vector2> points, Color primary, Color secondary,
		float width, float opacity, TrailShape shape = TrailShape.Taper, bool smoothen = true) {
		if (Main.dedServ || points == null || points.Count < 3 || !PrimitivePixelationSystem.CurrentlyRendering) return;
		activePrimary = primary;
		activeSecondary = secondary;
		activeWidth = width;
		activeOpacity = opacity;
		activeShape = shape;
		var settings = smoothen && points.Count > 4 ? Smooth : Angular;
		PrimitiveRenderer.RenderTrail(points, settings, points.Count * 2);
	}

	private static void FlushProjectiles() {
		projScheduled = false;
		int count = projCount;
		projCount = 0;
		for (int i = 0; i < count; i++) {
			Slot s = ProjSlots[i];
			RenderPixelated(s.Points, s.Primary, s.Secondary, s.Width, s.Opacity, s.Shape);
		}
	}

	private static void FlushNpcs() {
		npcScheduled = false;
		int count = npcCount;
		npcCount = 0;
		for (int i = 0; i < count; i++) {
			Slot s = NpcSlots[i];
			RenderPixelated(s.Points, s.Primary, s.Secondary, s.Width, s.Opacity, s.Shape);
		}
	}

	private static bool FillPoints(List<Vector2> dst, Vector2 head, in VfxTrail trail) {
		dst.Clear();
		dst.Add(head);
		for (int i = 0; i < trail.Count; i++) {
			Vector2 pt = trail.Sample(i);
			float dSq = Vector2.DistanceSquared(pt, dst[^1]);
			if (dSq > 140f * 140f) break;
			if (dSq < 2.25f) continue;
			dst.Add(pt);
		}
		return dst.Count >= 3;
	}

	private static float EvalWidth(float t) {
		float tail = 1f - t;
		return activeShape switch {
			TrailShape.Plume => activeWidth * (0.55f + 0.65f * MathF.Sin(t * MathHelper.Pi)) * (0.35f + 0.65f * tail),
			TrailShape.Blade => activeWidth * (1f - t * t),
			TrailShape.Bolt => activeWidth * 0.72f * MathHelper.Lerp(0.2f, 1f, tail),
			TrailShape.Collapse => activeWidth * 1.15f * MathF.Pow(tail, 1.5f),
			_ => activeWidth * tail * (0.65f + 0.35f * Utils.GetLerpValue(0f, 0.15f, t, true)),
		};
	}
	private static Color EvalColor(float t) {
		float fade = (1f - t * t) * activeOpacity;
		Color c = Color.Lerp(activePrimary, activeSecondary, Utils.GetLerpValue(0f, 0.75f, t, true)) * fade;
		return activeShape == TrailShape.Collapse ? c : c with { A = (byte)(c.A / 2) };
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Luminance.Core.Graphics;

namespace Wispbound.Common.Vfx.Kit;

public static partial class VfxTrails
{
	private static readonly List<Vector2> DirectPoints = new(VfxTrail.Length + 1);

	internal static void RenderPixelated(Vector2 head, in VfxTrail trail, Color primary, Color secondary,
		float width, float opacity, TrailShape shape = TrailShape.Taper) {
		if (Main.dedServ || !PrimitivePixelationSystem.CurrentlyRendering || !VfxArt.Visible(head, 260f)) return;
		if (FillPoints(DirectPoints, head, trail))
			RenderPixelated(DirectPoints, primary, secondary, width, opacity, shape);
	}
}

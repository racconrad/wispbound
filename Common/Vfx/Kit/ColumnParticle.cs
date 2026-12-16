using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// A pillar of light from a spot up past the top of the screen, however high the viewer is: a soft halo,
// a coloured body, a white heart and bright knots climbing it.
public sealed class ColumnParticle : WispParticle
{
	private readonly float _width, _lean;

	public override BlendState BlendState => BlendState.AlphaBlend;

	private ColumnParticle(Vector2 foot, Color color, float width, int lifetime, float lean) {
		Position = foot;
		DrawColor = color;
		_width = width;
		_lean = lean;
		Lifetime = lifetime;
		Opacity = 1f;
	}

	internal static void Spawn(Vector2 foot, Color color, float width, int lifetime, float lean = 0f) =>
		new ColumnParticle(foot, color, width, lifetime, lean).Emit(6000f);

	// Opens fast, holds, and closes to nothing.
	public override void Update() => Opacity = MathF.Min(1f, LifetimeRatio * 6f) * MathF.Min(1f, (1f - LifetimeRatio) * 2.5f);

	public override void Draw(SpriteBatch spriteBatch) {
		float height = Math.Max(1800f, Position.Y - Main.screenPosition.Y + 400f);
		Vector2 top = Position + new Vector2(_lean * height, -height);
		float half = _width * 0.5f * Opacity;
		for (float x = -half; x <= half; x += 2f) {
			float edge = Math.Abs(x) / Math.Max(1f, half);
			Color color = edge < 0.25f ? Color.White : Color.Lerp(Color.White, DrawColor, MathF.Min(1f, edge * 1.6f));
			Vector2 side = new(x, 0f);
			PixelShapes.Line(spriteBatch, Position + side, top + side, color * (Opacity * (1f - edge * edge * 0.85f)));
		}
		for (int i = 0; i < 9; i++) {
			float climb = (Main.GameUpdateCount * 0.012f + i / 9f) % 1f;
			Vector2 knot = Vector2.Lerp(Position, top, climb);
			Vector2 reach = new(half + 10f, 0f);
			PixelShapes.Line(spriteBatch, knot - reach, knot + reach, Color.Lerp(DrawColor, Color.White, 0.5f) * (Opacity * (1f - climb) * 0.8f));
		}
	}
}

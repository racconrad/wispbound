using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Systems.Sky.Islands;

// A bird seen from far off: two strokes that beat.
internal sealed class BirdParticle : WispParticle
{
	private readonly int phase;

	public BirdParticle(Vector2 position, Vector2 velocity, int phase) {
		Position = position;
		Velocity = velocity;
		this.phase = phase;
		Lifetime = 120;
		Opacity = 1f;
	}

	public override BlendState BlendState => BlendState.AlphaBlend;

	public override void Update() => Opacity = Math.Min(1f, Math.Min(LifetimeRatio * 6f, (1f - LifetimeRatio) * 6f));

	public override void Draw(SpriteBatch spriteBatch) {
		float lift = (float)Math.Sin((Time + phase) * 0.28f) * 6f;
		Color color = new Color(35, 45, 70) * Opacity;
		foreach (int side in new[] { -1, 1 }) {
			PixelShapes.Line(spriteBatch, Position, Position + new Vector2(side * 6f, -lift), color);
			PixelShapes.Line(spriteBatch, Position + new Vector2(side * 6f, -lift), Position + new Vector2(side * 12f, -lift * 0.4f + 2f), color);
		}
	}
}

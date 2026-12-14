using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Luminance.Assets;
using Luminance.Common.Easings;

namespace Wispbound.Common.Vfx.Kit;

// Soft round additive glow with a bright core, eased growth/fade, drag, and optional float/gravity.
public class GlowParticle : WispParticle
{
	private readonly float _drag;
	private readonly float _gravity;
	private readonly float _baseScale;

	public override BlendState BlendState => BlendState.Additive;

	public GlowParticle(Vector2 position, Vector2 velocity, Color color, float scale, int lifetime,
		float drag = 0.94f, float gravity = 0f) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		Scale = Vector2.One * scale;
		_baseScale = scale;
		Lifetime = lifetime;
		_drag = drag;
		_gravity = gravity;
		Opacity = 1f;
	}

	public override void Update() {
		Velocity *= _drag;
		Velocity.Y += _gravity;
		float t = LifetimeRatio;
		float envelope = t < 0.2f
			? EasingCurves.Sine.Evaluate(EasingType.Out, t / 0.2f)
			: 1f - EasingCurves.Quadratic.Evaluate(EasingType.In, (t - 0.2f) / 0.8f);
		Scale = Vector2.One * (_baseScale * (0.35f + 0.65f * envelope));
		Opacity = MathHelper.Clamp(envelope, 0f, 1f);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (!VfxArt.Visible(Position, 120f)) return;
		// Two hard discs, a coloured body and a white core, in 2x2 blocks like the sprites.
		MoonPixels.Disc(spriteBatch, Position, 11f * Scale.X, DrawColor * (Opacity * 0.55f));
		MoonPixels.Disc(spriteBatch, Position, 5f * Scale.X, Color.White * (Opacity * 0.7f));
	}
}

public sealed class RoundGlowParticle(Vector2 position, Vector2 velocity, Color color, float scale, int lifetime, float drag = 0.94f, float gravity = 0f)
	: GlowParticle(position, velocity, color, scale, lifetime, drag, gravity);

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Luminance.Common.Easings;

namespace Wispbound.Common.Vfx.Kit;

// Soft billowing puff for fog, mire spores, desert dust, and ghostly mist.
public sealed class SmokeParticle : WispParticle
{
	private readonly float _drag;
	private readonly float _gravity;
	private readonly float _startScale;
	private readonly float _endScale;
	private readonly bool _additive;

	public override BlendState BlendState => _additive ? BlendState.Additive : BlendState.AlphaBlend;

	public SmokeParticle(Vector2 position, Vector2 velocity, Color color, float startScale, float endScale,
		int lifetime, float drag = 0.93f, float gravity = -0.02f, bool additive = false) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		_startScale = startScale;
		_endScale = endScale;
		Scale = Vector2.One * startScale;
		Lifetime = lifetime;
		_drag = drag;
		_gravity = gravity;
		_additive = additive;
		Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
		RotationSpeed = Main.rand.NextFloat(-0.05f, 0.05f);
		Opacity = 0.75f;
	}

	public override void Update() {
		Velocity *= _drag;
		Velocity.Y += _gravity;
		float t = LifetimeRatio;
		float grow = EasingCurves.Cubic.Evaluate(EasingType.Out, t);
		Scale = Vector2.One * MathHelper.Lerp(_startScale, _endScale, grow);
		Opacity = (t < 0.15f ? t / 0.15f : 1f - EasingCurves.Sine.Evaluate(EasingType.In, (t - 0.15f) / 0.85f)) * (_additive ? 0.65f : 0.45f);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (!VfxArt.Visible(Position, 160f)) return;
		// A checkered rim around a solid middle: smoke stays see-through without a soft texture.
		PixelShapes.Disc(spriteBatch, Position, 13f * Scale.X, DrawColor * Opacity, checker: true);
		PixelShapes.Disc(spriteBatch, Position, 7f * Scale.X, DrawColor * (Opacity * 0.8f));
	}
}

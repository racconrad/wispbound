using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Luminance.Assets;
using Luminance.Common.Easings;

namespace Wispbound.Common.Vfx.Kit;

// Round ember, only gently stretched by speed: a pinched bloom line read as a diamond in game.
public sealed class SparkParticle : WispParticle
{
	private readonly float _drag;
	private readonly float _gravity;
	private readonly float _baseScale;

	public override BlendState BlendState => BlendState.Additive;

	public SparkParticle(Vector2 position, Vector2 velocity, Color color, float scale, int lifetime,
		float drag = 0.92f, float gravity = 0f) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		_baseScale = scale;
		Scale = Vector2.One * scale;
		Lifetime = lifetime;
		_drag = drag;
		_gravity = gravity;
		Rotation = velocity.LengthSquared() > 0.01f ? velocity.ToRotation() : 0f;
		Opacity = 1f;
	}

	public override void Update() {
		Velocity *= _drag;
		Velocity.Y += _gravity;
		if (Velocity.LengthSquared() > 0.04f)
			Rotation = Velocity.ToRotation();
		float fade = 1f - EasingCurves.Quadratic.Evaluate(EasingType.In, LifetimeRatio);
		float stretch = MathHelper.Clamp(1f + Velocity.Length() * 0.08f, 1f, 1.6f);
		Scale = new Vector2(_baseScale * stretch, _baseScale) * (0.35f + 0.65f * fade);
		Opacity = fade;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		Texture2D glow = MiscTexturesRegistry.BloomCircleSmall.Value;
		Vector2 size = new(Scale.X / glow.Width, Scale.Y / glow.Height);
		DrawSprite(spriteBatch, glow, Position, DrawColor * (Opacity * 0.8f), Rotation, size * 16f);
		DrawSprite(spriteBatch, glow, Position, Color.White * (Opacity * 0.7f), Rotation, size * 6f);
	}
}

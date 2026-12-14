using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Luminance.Common.Easings;

namespace Wispbound.Common.Vfx.Kit;

// Tumbling solid shard (vanilla Extra_75 with a sparkle core). Normal blending, so it stays readable on a bright sky.
public sealed class ShardParticle : WispParticle
{
	private readonly float _drag;
	private readonly float _gravity;
	private readonly float _baseScale;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public ShardParticle(Vector2 position, Vector2 velocity, Color color, float scale, int lifetime,
		float drag = 0.93f, float gravity = 0.04f) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		_baseScale = scale;
		Scale = Vector2.One * scale;
		Lifetime = lifetime;
		_drag = drag;
		_gravity = gravity;
		Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
		RotationSpeed = Main.rand.NextFloat(0.14f, 0.28f) * (Main.rand.NextBool() ? 1f : -1f);
		Opacity = 1f;
	}

	public override void Update() {
		Velocity *= _drag;
		Velocity.Y += _gravity;
		float fade = 1f - EasingCurves.Quartic.Evaluate(EasingType.In, LifetimeRatio);
		Opacity = fade;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		Texture2D shard = VanillaVfx.Texture(VanillaVfx.Wisp);
		Rectangle one = new(0, 0, shard.Width, shard.Height / 2);
		if (!VfxArt.Visible(Position, 300f)) return;
		Vector2 at = Position - Main.screenPosition;
		float size = _baseScale * 0.6f * (1f - LifetimeRatio * 0.6f);
		Color tint = LifetimeRatio < 0.2f ? Color.Lerp(Color.White, DrawColor, LifetimeRatio / 0.2f) : DrawColor;
		spriteBatch.Draw(shard, at, one, tint * Opacity, Rotation, one.Size() * 0.5f, size, SpriteEffects.None, 0f);
		VfxTextures.Bloom(spriteBatch, at, Color.White, 10f * size, Opacity * 0.6f);
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

internal enum Flake { Grain, Leaf, Snow }

// A solid piece of matter in Terraria's pixel size: sand, spray, a leaf or a snowflake.
public sealed class FlakeParticle : WispParticle
{
	private readonly Flake _kind;
	private readonly float _gravity;
	private readonly float _phase;

	public override BlendState BlendState => BlendState.AlphaBlend;

	private FlakeParticle(Flake kind, Vector2 position, Vector2 velocity, Color color, int lifetime, float gravity) {
		_kind = kind;
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		Lifetime = lifetime;
		_gravity = gravity;
		_phase = Main.rand.NextFloat(MathHelper.TwoPi);
		Opacity = 1f;
	}

	internal static void Spawn(Flake kind, Vector2 position, Vector2 velocity, Color color, int lifetime, float gravity) =>
		new FlakeParticle(kind, position, velocity, color, lifetime, gravity).Emit();

	internal static void Spray(Flake kind, Vector2 center, Color color, int count, float speed, float gravity) {
		for (int i = 0; i < count; i++)
			Spawn(kind, center, Main.rand.NextVector2Circular(speed, speed) - Vector2.UnitY * speed * 0.4f, color,
				Main.rand.Next(20, 34), gravity);
	}

	public override void Update() {
		Velocity *= 0.95f;
		Velocity.Y += _gravity;
		// Leaves and snow drift from side to side as they fall.
		if (_kind != Flake.Grain) Velocity.X += MathF.Sin(_phase + LifetimeRatio * 14f) * 0.06f;
		Opacity = LifetimeRatio < 0.7f ? 1f : (1f - LifetimeRatio) / 0.3f;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (!VfxArt.Visible(Position, 40f)) return;
		Color color = DrawColor * Opacity;
		if (_kind == Flake.Snow) {
			PixelShapes.Line(spriteBatch, Position - new Vector2(2f, 0f), Position + new Vector2(2f, 0f), color);
			PixelShapes.Line(spriteBatch, Position - new Vector2(0f, 2f), Position + new Vector2(0f, 2f), color);
			return;
		}
		Vector2 tail = _kind == Flake.Leaf ? (_phase + LifetimeRatio * 8f).ToRotationVector2() * 4f : Vector2.Zero;
		PixelShapes.Line(spriteBatch, Position, Position + tail, color);
	}
}

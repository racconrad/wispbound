using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// A four-pointed glint that opens and closes.
public sealed class TwinkleParticle : WispParticle
{
	private readonly float _radius;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public TwinkleParticle(Vector2 position, Color color, float radius, int lifetime, Vector2 velocity = default) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		_radius = radius;
		Lifetime = lifetime;
	}

	public override void Update() {
		Velocity *= 0.9f;
		Scale = Vector2.One * _radius * MathF.Sin(MathHelper.Pi * LifetimeRatio);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (!VfxArt.Visible(Position, 40f) || Scale.X < 1f) return;
		Vector2 across = new(Scale.X, 0f), down = new(0f, Scale.X);
		MoonPixels.Line(spriteBatch, Position - across, Position + across, DrawColor);
		MoonPixels.Line(spriteBatch, Position - down, Position + down, DrawColor);
		MoonPixels.Disc(spriteBatch, Position, Math.Max(2f, Scale.X * 0.3f), Color.White);
	}
}

// A crescent, half or full moon that shows for an instant.
public sealed class MoonPhaseParticle : WispParticle
{
	private const float Radius = 14f;
	private readonly int _phase;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public MoonPhaseParticle(Vector2 position, int phase, Color color, int lifetime = 26) {
		Position = position;
		_phase = phase;
		DrawColor = color;
		Lifetime = lifetime;
	}

	public override void Update() => Opacity = 1f - LifetimeRatio * LifetimeRatio;

	public override void Draw(SpriteBatch spriteBatch) {
		if (!VfxArt.Visible(Position, 60f)) return;
		Color color = DrawColor * Opacity;
		if (_phase == 0) MoonPixels.Crescent(spriteBatch, Position, MathHelper.Pi, Radius, 6f, color, 2.8f);
		else if (_phase == 2) MoonPixels.Disc(spriteBatch, Position, Radius, color);
		else
			for (float y = -Radius; y <= Radius; y += 2f)
				MoonPixels.Line(spriteBatch, Position + new Vector2(0f, y),
					Position + new Vector2(MathF.Sqrt(Radius * Radius - y * y), y), color);
	}
}

// A mote that leaves a point and curves into a player.
public sealed class HomingMoteParticle : WispParticle
{
	private readonly Vector2 _from;
	private readonly int _player;
	private readonly float _bend;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public HomingMoteParticle(Vector2 from, int player, Color color, int lifetime) {
		Position = _from = from;
		_player = player;
		_bend = Main.rand.NextFloat(-90f, 90f);
		DrawColor = color;
		Lifetime = lifetime;
	}

	public override void Update() {
		Vector2 goal = Main.player[_player].MountedCenter;
		float t = LifetimeRatio;
		Vector2 side = (goal - _from).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
		Position = Vector2.Lerp(_from, goal, t * t) + side * _bend * MathF.Sin(MathHelper.Pi * t);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (!VfxArt.Visible(Position, 40f)) return;
		MoonPixels.Disc(spriteBatch, Position, 4f, DrawColor);
		MoonPixels.Disc(spriteBatch, Position, 2f, Color.White);
	}
}

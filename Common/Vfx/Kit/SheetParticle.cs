using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// Plays frames [first, first + count) of a sheet once over its lifetime, fading out at the end.
public sealed class SheetParticle : WispParticle
{
	private readonly VfxSheet _sheet;
	private readonly int _first;
	private readonly int _count;
	private readonly float _drag;
	private readonly float _gravity;
	private readonly bool _ground;
	private readonly SpriteEffects _effects;

	private readonly bool _additive;

	public override BlendState BlendState => _additive ? BlendState.Additive : BlendState.AlphaBlend;

	public SheetParticle(VfxSheet sheet, int first, int count, Vector2 position, Vector2 velocity, float rotation,
		int lifetime, Color color, float drag = 1f, float gravity = 0f, bool ground = false, bool flip = false, bool additive = false, float spin = 0f) {
		_additive = additive;
		_sheet = sheet;
		_first = first;
		_count = count;
		_drag = drag;
		_gravity = gravity;
		_ground = ground;
		_effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Position = position;
		Velocity = velocity;
		Rotation = rotation;
		RotationSpeed = spin;
		DrawColor = color;
		Lifetime = lifetime;
	}

	public override void Update() {
		Velocity *= _drag;
		Velocity.Y += _gravity;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		int frame = _first + System.Math.Min(_count - 1, (int)(LifetimeRatio * _count));
		float fade = 1f - System.MathF.Pow(System.Math.Max(0f, (LifetimeRatio - 0.7f) / 0.3f), 2f);
		_sheet.Draw(spriteBatch, frame, Position, DrawColor * fade, Rotation, _effects, _ground);
	}
}

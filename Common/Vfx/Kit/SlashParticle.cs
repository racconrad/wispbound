using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// The crescent a cut leaves behind, following the swinger: thin for a cut, deep and bright for a finisher.
public sealed class SlashParticle : WispParticle
{
	private readonly Player _player;
	private readonly float _radius;
	private readonly int _depth, _direction;

	public override BlendState BlendState => BlendState.AlphaBlend;

	private SlashParticle(Player player, Color color, float radius, int lifetime, int depth) {
		_player = player;
		_radius = radius;
		_depth = depth;
		_direction = player.direction;
		Position = player.MountedCenter;
		DrawColor = color;
		Lifetime = lifetime;
		Opacity = 1f;
	}

	internal static void Spawn(Player player, Color color, float radius, int lifetime, int depth) =>
		new SlashParticle(player, color, radius, lifetime, depth).Emit(radius + 200f);

	public override void Update() {
		Position = _player.MountedCenter;
		Opacity = 1f - LifetimeRatio * LifetimeRatio;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		// From behind the shoulder down to the front, mirrored when facing left.
		float head = MathHelper.Lerp(-2.2f, 1.1f, MathHelper.Clamp(LifetimeRatio * 2.2f, 0f, 1f));
		float swept = MathHelper.Min(2.2f, head + 2.2f);
		for (int layer = 0; layer < _depth * 3; layer++) {
			float r = _radius - layer * 3f;
			Color color = layer == 0 ? Color.Lerp(DrawColor, Color.White, 0.7f) : DrawColor * (1f - layer / (_depth * 3f + 1f));
			Vector2 from = At(head, r);
			for (int i = 1; i <= 14; i++) {
				Vector2 to = At(head - swept * i / 14f, r);
				PixelShapes.Line(spriteBatch, from, to, color * (Opacity * (1f - i / 15f)));
				from = to;
			}
		}
	}

	private Vector2 At(float angle, float radius) {
		Vector2 way = angle.ToRotationVector2();
		return Position + new Vector2(way.X * _direction, way.Y * _player.gravDir) * radius;
	}
}

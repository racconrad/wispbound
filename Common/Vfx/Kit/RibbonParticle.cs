using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Luminance.Assets;
using Luminance.Common.Easings;

namespace Wispbound.Common.Vfx.Kit;

// Self-trailing curving ribbon particle (wisps, musical notes, wind threads) with zero-alloc inline history.
public sealed class RibbonParticle : WispParticle
{
	private const int History = 6;

	[InlineArray(History)]
	private struct TrailBuf { private Vector2 first; }

	private TrailBuf _pts;
	private int _count;
	private readonly float _curl;
	private readonly float _drag;
	private readonly float _width;

	public override BlendState BlendState => BlendState.Additive;

	public RibbonParticle(Vector2 position, Vector2 velocity, Color color, float width, int lifetime,
		float curl = 0.05f, float drag = 0.96f) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		_width = width;
		Lifetime = lifetime;
		_curl = curl;
		_drag = drag;
		_pts[0] = position;
		_count = 1;
		Opacity = 1f;
	}

	public override void Update() {
		Velocity = Velocity.RotatedBy(_curl) * _drag;
		for (int i = System.Math.Min(_count, History - 1); i >= 1; i--)
			_pts[i] = _pts[i - 1];
		_pts[0] = Position;
		if (_count < History) _count++;
		Opacity = 1f - EasingCurves.Quadratic.Evaluate(EasingType.In, LifetimeRatio);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		Texture2D seg = MiscTexturesRegistry.BloomLineTexture.Value;
		Vector2 screen = Main.screenPosition;
		for (int i = 0; i < _count - 1; i++) {
			Vector2 a = _pts[i];
			Vector2 b = _pts[i + 1];
			Vector2 diff = b - a;
			float len = diff.Length();
			if (len < 0.8f || len > 120f) continue;
			float w = 1f - i / (float)_count;
			Vector2 mid = (a + b) * 0.5f - screen;
			float rot = diff.ToRotation() + MathHelper.PiOver2;
			Vector2 scale = new((_width * w) / seg.Width, (len * 1.45f) / seg.Height);
			spriteBatch.Draw(seg, mid, null, DrawColor * (Opacity * w * 0.85f), rot, seg.Size() * 0.5f, scale, SpriteEffects.None, 0f);
		}
	}
}

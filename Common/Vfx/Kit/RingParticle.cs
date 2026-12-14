using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Luminance.Common.Easings;

namespace Wispbound.Common.Vfx.Kit;

// Expanding or inward-collapsing shockwave ring with optional aspect squash (for floor slams / bells) and dark void core.
public sealed class RingParticle : WispParticle
{
	private readonly float _startRadius;
	private readonly float _endRadius;
	private readonly Vector2 _aspect;
	private readonly bool _darkCore;

	// Soft rings add light through alpha-zero colours, which only works under alpha blending.
	public override BlendState BlendState => BlendState.AlphaBlend;

	public RingParticle(Vector2 position, Color color, float startRadius, float endRadius, int lifetime,
		float rotation = 0f, Vector2? aspect = null, bool darkCore = false) {
		Position = position;
		DrawColor = color;
		_startRadius = startRadius;
		_endRadius = endRadius;
		_aspect = aspect ?? Vector2.One;
		_darkCore = darkCore;
		Lifetime = lifetime;
		Rotation = rotation;
		RotationSpeed = darkCore ? -0.08f : 0.05f;
		Opacity = 1f;
	}

	public override void Update() {
		float t = LifetimeRatio;
		float ease = _endRadius < _startRadius
			? EasingCurves.Quadratic.Evaluate(EasingType.In, t)
			: EasingCurves.Exp.Evaluate(EasingType.Out, t);
		float r = MathHelper.Lerp(_startRadius, _endRadius, ease);
		Scale = new Vector2(r) * _aspect;
		Opacity = (1f - EasingCurves.Quadratic.Evaluate(EasingType.In, t)) * 0.85f;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (!TextureAssets.Extra[174].IsLoaded || !TextureAssets.Extra[197].IsLoaded || !VfxArt.Visible(Position, Scale.X + 60f)) return;
		float radius = Scale.X / _aspect.X;
		if (_darkCore) {
			Texture2D ring = TextureAssets.Extra[174].Value;
			DrawSprite(spriteBatch, ring, Position, new Color(12, 4, 22) * (Opacity * 0.85f), -Rotation, Scale * 2f / ring.Size() * 0.92f);
		}
		// A pale leading edge and a coloured band behind it, thicker while the wave is young, all in 2x2 blocks.
		MoonPixels.Ring(spriteBatch, Position, radius, _aspect, Color.Lerp(DrawColor, Color.White, 0.6f) * Opacity);
		MoonPixels.Ring(spriteBatch, Position, radius - 2f, _aspect, DrawColor * (Opacity * 0.8f));
		if (Opacity > 0.5f) MoonPixels.Ring(spriteBatch, Position, radius - 4f, _aspect, DrawColor * (Opacity * 0.45f));
	}
}

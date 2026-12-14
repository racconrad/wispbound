using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

// The sword's magic: a crescent of light, thick in the middle and thin at the tips, drawn from crossed slivers.
internal static class SovereignArc
{
	private const int Slivers = 18;

	public static void Draw(SpriteBatch batch, Vector2 center, float facing, float radius, float spread, float width, Color color, float alpha) {
		if (alpha <= 0.01f)
			return;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Rectangle one = new(0, 0, 1, 1);
		float step = 2f * spread / (Slivers - 1);
		for (int layer = 0; layer < 3; layer++) {
			Color tint = layer == 2 ? Color.White : color;
			float thickness = layer == 0 ? width * 1.9f : layer == 1 ? width : width * 0.3f;
			float strength = layer == 0 ? 0.2f : layer == 1 ? 0.5f : 0.9f;
			for (int k = 0; k < Slivers; k++) {
				float angle = facing - spread + k * step;
				float taper = MathF.Sin(MathF.PI * (k + 0.5f) / Slivers);
				batch.Draw(pixel, center + angle.ToRotationVector2() * radius, one, new Color(tint.R, tint.G, tint.B, 0) * (alpha * strength * taper),
					angle + MathHelper.PiOver2, new Vector2(0.5f), new Vector2(radius * step * 1.5f + 2f, thickness * taper + 1f), SpriteEffects.None, 0f);
			}
		}
	}
}

// A crescent that opens and fades: the cut a sword leaves in the air.
internal sealed class SovereignSlashParticle : WispParticle
{
	private readonly float _radius;
	private readonly float _spread;
	private readonly float _width;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public SovereignSlashParticle(Vector2 center, float facing, float radius, float spread, float width, Color color, int lifetime) {
		Position = center;
		Rotation = facing;
		DrawColor = color;
		_radius = radius;
		_spread = spread;
		_width = width;
		Lifetime = lifetime;
		Opacity = 1f;
	}

	public override void Update() => Opacity = 1f - LifetimeRatio * LifetimeRatio;

	public override void Draw(SpriteBatch spriteBatch) {
		float radius = _radius * (1f + 0.12f * LifetimeRatio), width = _width * (1f - 0.5f * LifetimeRatio);
		Vector2 world = Position;
		float facing = Rotation, spread = _spread, alpha = Opacity;
		Color color = DrawColor;
		PixelLayer.Submit((batch, screen) => SovereignArc.Draw(batch, world - screen, facing, radius, spread, width, color, alpha));
	}
}

// The echo of a piece: its silhouette in cyan light that drifts up and dissolves.
internal sealed class SovereignShadeParticle : WispParticle
{
	private readonly string _path;
	private readonly int _state;
	private readonly float _growth;
	private readonly float _strength;
	private readonly float _rim;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public SovereignShadeParticle(Vector2 position, Vector2 velocity, string path, int state, float rotation,
		int lifetime, float growth, float strength, float rim) {
		Position = position;
		Velocity = velocity;
		Rotation = rotation;
		_path = path;
		_state = state;
		_growth = growth;
		_strength = strength;
		_rim = rim;
		Lifetime = lifetime;
		Scale = Vector2.One;
		Opacity = 1f;
	}

	public override void Update() {
		Velocity *= 0.985f;
		float t = LifetimeRatio;
		Scale = Vector2.One * MathHelper.Lerp(1f, _growth, 1f - (1f - t) * (1f - t));
		Opacity = MathF.Pow(1f - t, 1.4f) * _strength;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		Texture2D texture = SovereignArt.Get(_path, _state, false);
		DrawSprite(spriteBatch, texture, Position, new Color(50, 170, 215, 0) * (Opacity * 0.55f), Rotation, Scale);
		DrawSprite(spriteBatch, texture, Position, new Color(170, 235, 255, 0) * (Opacity * _rim * 0.6f), Rotation, Scale * 1.05f);
	}
}

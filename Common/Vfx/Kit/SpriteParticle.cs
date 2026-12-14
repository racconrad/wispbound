using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// A vanilla sprite (see VanillaVfx) that grows or shrinks, spins and fades; a multi-frame strip plays once over its life.
public sealed class SpriteParticle : WispParticle
{
	private readonly string _asset;
	private readonly float _from, _to, _spin, _drag;
	private readonly bool _additive;
	private readonly Vector2 _stretch;

	public override BlendState BlendState => _additive ? BlendState.Additive : BlendState.AlphaBlend;

	public SpriteParticle(Vector2 position, Vector2 velocity, string asset, Color color, float from, float to, int lifetime,
		float rotation = 0f, float spin = 0f, float drag = 1f, bool additive = true, Vector2? stretch = null) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		_asset = asset;
		_from = from;
		_to = to;
		Lifetime = lifetime;
		Rotation = rotation;
		_spin = spin;
		_drag = drag;
		_additive = additive;
		_stretch = stretch ?? Vector2.One;
		Opacity = 1f;
	}

	public override void Update() {
		Velocity *= _drag;
		Rotation += _spin;
		float grow = 1f - (1f - LifetimeRatio) * (1f - LifetimeRatio);
		Scale = Vector2.One * MathHelper.Lerp(_from, _to, grow);
		// full strength for the first third, then gone
		Opacity = LifetimeRatio < 0.3f ? 1f : 1f - (LifetimeRatio - 0.3f) / 0.7f;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		Texture2D texture = VanillaVfx.Texture(_asset);
		int frames = VanillaVfx.Frames(_asset, texture), height = texture.Height / frames;
		Rectangle source = new(0, System.Math.Min(frames - 1, (int)(LifetimeRatio * frames)) * height, texture.Width, height);
		if (!VfxArt.Visible(Position, 300f)) return;
		// drawn on the 2x2 pixel grid of the mod's art
		Vector2 screen = Position - Main.screenPosition;
		screen = new Vector2(MathF.Round(screen.X / 2f) * 2f, MathF.Round(screen.Y / 2f) * 2f);
		spriteBatch.Draw(texture, screen, source, DrawColor * Opacity, Rotation, source.Size() * 0.5f,
			Scale * _stretch, SpriteEffects.None, 0f);
	}
}

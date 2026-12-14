using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// A straight ray of light that thins out and fades.
public sealed class BeamParticle : WispParticle
{
	private readonly Vector2 _from;
	private readonly Vector2 _to;

	public override BlendState BlendState => BlendState.AlphaBlend;

	private BeamParticle(Vector2 from, Vector2 to, Color color, int lifetime) {
		_from = from;
		_to = to;
		Position = Vector2.Lerp(from, to, 0.5f);
		DrawColor = color;
		Lifetime = lifetime;
		Opacity = 1f;
	}

	internal static void Spawn(Vector2 from, Vector2 to, Color color, int lifetime = 18) =>
		new BeamParticle(from, to, color, lifetime).Emit(Vector2.Distance(from, to) + 220f);

	public override void Update() => Opacity = 1f - LifetimeRatio;

	public override void Draw(SpriteBatch spriteBatch) {
		Vector2 side = (_to - _from).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 2f;
		if (LifetimeRatio < 0.6f) {
			PixelShapes.Line(spriteBatch, _from + side, _to + side, DrawColor * Opacity);
			PixelShapes.Line(spriteBatch, _from - side, _to - side, DrawColor * Opacity);
		}
		PixelShapes.Line(spriteBatch, _from, _to, Color.Lerp(DrawColor, Color.White, 0.7f) * Opacity);
	}
}

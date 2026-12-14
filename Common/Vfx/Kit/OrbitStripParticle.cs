using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// A paper talisman strip circling its caster.
public sealed class OrbitStripParticle : WispParticle
{
	private readonly Player _owner;
	private readonly float _angle;
	private static readonly Color Paper = new(255, 249, 181);
	private static readonly Color Ink = new(126, 40, 48);

	public override BlendState BlendState => BlendState.AlphaBlend;

	public OrbitStripParticle(Player owner, float angle) {
		_owner = owner;
		_angle = angle;
		Position = owner.MountedCenter;
		Lifetime = 34;
	}

	public override void Update() {
		float a = _angle + LifetimeRatio * 5f;
		Position = _owner.MountedCenter + new Vector2(MathF.Cos(a) * 32f, MathF.Sin(a) * 14f);
		Opacity = MathF.Sin(MathHelper.Pi * LifetimeRatio);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		for (int x = -2; x <= 2; x += 2)
			PixelShapes.Line(spriteBatch, Position + new Vector2(x, -7f), Position + new Vector2(x, 7f), Paper * Opacity);
		PixelShapes.Line(spriteBatch, Position + new Vector2(0f, -3f), Position + new Vector2(0f, 3f), Ink * Opacity);
	}
}

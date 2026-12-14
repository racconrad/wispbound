using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Common.Vfx.Kit;

// Ghost fire built from rising circles in 2x2 blocks: each orb climbs, shrinks and cools from a white core to its
// colour over a faint halo. It replaces the drawn fire sheets so weapons and bosses can tint and size it freely.
public sealed class WispOrbParticle : WispParticle
{
	private readonly float _radius;

	public override BlendState BlendState => BlendState.Additive;

	public WispOrbParticle(Vector2 position, Vector2 velocity, Color color, float radius, int lifetime) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		_radius = radius;
		Lifetime = lifetime;
		Opacity = 1f;
	}

	public override void Update() {
		Velocity.X *= 0.95f;
		Velocity.Y -= 0.05f;
		Opacity = 1f - LifetimeRatio * LifetimeRatio;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (!VfxArt.Visible(Position, 80f)) return;
		float r = _radius * (1f - LifetimeRatio * 0.8f);
		WispFlame.Orb(spriteBatch, Position, r, DrawColor, Opacity, 1f - LifetimeRatio);
	}
}

public static class WispFlame
{
	// One orb: halo, body and a white core that fades out as the orb cools (heat 1 to 0).
	public static void Orb(SpriteBatch batch, Vector2 world, float radius, Color color, float alpha, float heat = 1f) {
		Color light = color with { A = 0 };
		PixelShapes.Disc(batch, world, radius + 4f, light * (0.22f * alpha), checker: true);
		PixelShapes.Disc(batch, world, radius, light * (0.75f * alpha));
		if (heat > 0.25f) PixelShapes.Disc(batch, world, radius * 0.45f * heat, Color.White with { A = 0 } * (0.8f * alpha));
	}

	// A standing flame for a projectile's own draw: a stack of orbs that shrink and sway as they rise from its base.
	public static void Draw(SpriteBatch batch, Vector2 world, Color color, float size, int seed, float alpha) {
		float t = Main.GameUpdateCount * 0.18f + seed * 1.7f;
		for (int i = 0; i < 4; i++) {
			float rise = (t * 0.6f + i) % 4f;
			float r = size * (10f - rise * 2.2f);
			if (r < 2f) continue;
			Vector2 at = world + new Vector2(MathF.Sin(t + i * 2.1f) * size * 2.5f, -rise * size * 7f);
			Orb(batch, at, r, color, alpha * (1f - rise / 5f), 1f - rise / 4f);
		}
	}

	// Loose orbs lifting off a point, for fires, trails and weapon hits.
	public static void Emit(Vector2 at, Vector2 velocity, Color color, float size = 1f, int count = 1, float spread = 8f) {
		if (Main.dedServ || !VfxArt.Visible(at, 200f)) return;
		for (int i = 0; i < count; i++)
			new WispOrbParticle(at + Main.rand.NextVector2Circular(spread, spread),
				velocity + new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -Main.rand.NextFloat(0.6f, 1.6f)),
				color, size * Main.rand.NextFloat(4f, 7f), Main.rand.Next(22, 34)).Emit();
	}
}

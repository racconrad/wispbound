using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Kit.World;

public enum ParticleMaterial { Spark, Ice, Ember, Drop }

public sealed partial class WorldParticle : WispParticle
{
	private readonly ParticleMaterial material;
	private readonly bool fragment;
	private readonly float size;
	private int bounces;
	private bool resting;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public WorldParticle(Vector2 position, Vector2 velocity, Color color, ParticleMaterial material,
		float scale = 1f, int lifetime = 48, bool fragment = true) {
		Position = position;
		Velocity = velocity;
		DrawColor = color;
		this.material = material;
		this.fragment = fragment;
		size = float.IsFinite(scale) ? Math.Clamp(scale, 0.25f, 2f) : 1f;
		Scale = Vector2.One * size;
		Lifetime = Math.Clamp(lifetime, 1, 120);
		Opacity = 1f;
	}

	public override void Update() {
		if (Main.dedServ || Main.gameMenu || Time >= Lifetime) return;
		if (!resting) {
			Velocity *= material == ParticleMaterial.Ember ? 0.97f : 0.99f;
			Velocity.Y += material == ParticleMaterial.Ember ? -0.025f : 0.16f;
		}
		Opacity = Math.Clamp(1f - LifetimeRatio, 0f, 1f);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (Main.dedServ || Time >= Lifetime || !Finite(Position)) return;
		Vector2 extent = material == ParticleMaterial.Drop ? new Vector2(1f, resting ? 1f : 2f) : new Vector2(2f, 1f);
		spriteBatch.Draw(TextureAssets.MagicPixel.Value, Position - Main.screenPosition,
			new Rectangle(0, 0, 1, 1), DrawColor * (Opacity * 0.85f), Rotation,
			new Vector2(0.5f), extent * size, SpriteEffects.None, 0f);
	}

	private static bool Finite(Vector2 value) => float.IsFinite(value.X) && float.IsFinite(value.Y);
}

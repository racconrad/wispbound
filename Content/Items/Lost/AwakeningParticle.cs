using System;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Lost;

namespace Wispbound.Content.Items.Lost;

// The awakening: a column of light, the rusted shape burning away and the true colours coming through.
internal sealed class AwakeningParticle : WispParticle
{
	public const int Life = 110;

	private readonly Item item;
	private readonly int rust, born;
	private bool burst;

	public override BlendState BlendState => BlendState.AlphaBlend;

	public AwakeningParticle(Item item, int rust) {
		this.item = item;
		this.rust = rust;
		born = item.type;
		Position = item.Center;
		Lifetime = Life;
		Main.instance.LoadItem(rust);
		Main.instance.LoadItem(born);
	}

	// Motes drawn into a relic that is sinking.
	public static void Gather(Vector2 center) {
		if (!Main.rand.NextBool(2)) return;
		Vector2 from = center + Main.rand.NextVector2CircularEdge(70f, 70f);
		new SparkParticle(from, (center - from) * 0.05f, Main.rand.NextBool() ? Light.Blue : Color.White, 1f, 24, 0.98f).Emit();
	}

	public override void Update() {
		if (item.active && item.type == born) Position = item.Center;
		if (burst || LifetimeRatio < 0.5f) return;
		burst = true;
		MoonPixels.Burst(Position, Light.Blue, 110f);
		MoonPixels.Burst(Position, Light.Gold, 60f);
		for (int i = 0; i < 18; i++)
			new ShardParticle(Position, Main.rand.NextVector2Circular(4f, 4f), new Color(180, 90, 45), 0.5f, 50).Emit();
		SoundEngine.PlaySound(SoundID.Item4, Position);
	}

	public override void Draw(SpriteBatch spriteBatch) {
		float t = LifetimeRatio, open = MathF.Sin(MathHelper.Pi * t);
		float half = 22f * open;
		for (float x = -half; x <= half; x += 4f) {
			float near = 1f - Math.Abs(x) / (half + 1f);
			Color band = (near > 0.7f ? Color.White : near > 0.35f ? Light.Gold : Light.Blue) * (0.55f * open);
			MoonPixels.Line(spriteBatch, Position + new Vector2(x, 24f), Position + new Vector2(x, -60f - 200f * open * near), band);
		}
		float radius = 70f * (1f - open) + 26f;
		for (int i = 0; i < 6; i++) {
			Vector2 at = Position + (t * 9f + i * MathHelper.TwoPi / 6f).ToRotationVector2() * radius;
			MoonPixels.Star(spriteBatch, at, 4f + 7f * open, i % 2 == 0 ? Light.Gold : Light.Blue);
		}
		if (t >= 0.5f) return;
		float turned = t * 2f;
		DrawSprite(spriteBatch, TextureAssets.Item[rust].Value, Position, Color.White * (1f - turned), 0f, Vector2.One);
		DrawSprite(spriteBatch, TextureAssets.Item[born].Value, Position, Color.White * turned, 0f, Vector2.One);
	}
}

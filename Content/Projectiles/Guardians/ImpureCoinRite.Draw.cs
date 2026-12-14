using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Vfx;
using Wispbound.Content.Items;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Guardians;

public partial class ImpureCoinRite
{
	private const int Branches = 9, Steps = 7;

	private const float FightReach = 210f;

	// Pixels of crack on the seal: a slow growth while the coin spins, a first wave that recoils, a second that holds.
	private float CrackReach(int age) {
		if (age < FlightEnd) return 0f;
		if (age < BurstAt) {
			float spun = (age - FlightEnd) / (float)(BurstAt - FlightEnd);
			return 50f * spun * spun;
		}
		if (age < SecondWave) {
			float t = (age - BurstAt) / (float)(SecondWave - BurstAt);
			return 50f + 70f * (t < 0.45f ? Ease(t / 0.45f) : 1f - 0.4f * Ease((t - 0.45f) / 0.55f));
		}
		return 92f + (FightReach - 92f) * Ease(Math.Min(1f, (age - SecondWave) / 40f));
	}

	public override bool PreDraw(ref Color lightColor) {
		int age = Age;
		SpriteBatch batch = Main.spriteBatch;
		Vector2 center = Projectile.Center - Main.screenPosition;
		if (age < BurstAt) DrawCoin(batch, center, age);
		else if (age < BurstAt + 14) VfxTextures.Bloom(batch, target - Main.screenPosition, Pale, 140f * (1f - (age - BurstAt) / 14f) + 30f, 1f - (age - BurstAt) / 14f);
		return false;
	}

	private void DrawCoin(SpriteBatch batch, Vector2 center, int age) {
		float wings = Ease(Math.Clamp((age - FloatEnd) / (float)(WingEnd - FloatEnd), 0f, 1f));
		if (wings > 0f) DrawWings(batch, center, wings, age);
		// Once the wings are open the coin turns on its vertical axis, faster and faster, through the flight and up to the burst.
		float spin = Math.Max(0, age - SpinStart), length = BurstAt - SpinStart;
		float turn = 0.12f * spin + 0.9f * spin * spin * spin / (3f * length * length);
		float width = spin > 0 ? MathF.Cos(turn) : 1f;
		float charge = spin / length;
		Texture2D coin = TextureAssets.Item[ModContent.ItemType<ImpureCoin>()].Value;
		Rectangle frame = coin.Bounds;
		if (MathF.Abs(width) < 0.12f)  // edge on: only the rim of the coin shows
			VfxArt.Line(batch, center + new Vector2(0f, -frame.Height * 0.5f), center + new Vector2(0f, frame.Height * 0.5f), Pale, 2f, 1f);
		else
			batch.Draw(coin, center, frame, Color.White, 0f, frame.Size() * 0.5f, new Vector2(MathF.Abs(width), 1f), SpriteEffects.None, 0f);
		if (spin > 0) VfxTextures.Bloom(batch, center, Violet, 8f + charge * 30f, charge * charge * 0.8f);
	}

	// The wings are their own sprite, a whole pair per beat, far larger than the coin; they open out of it while it floats.
	private void DrawWings(SpriteBatch batch, Vector2 center, float spread, int age) {
		Texture2D sheet = TextureAssets.Projectile[Type].Value;
		int beat = age / (age < FlightEnd ? 6 : 12) % 4;
		Rectangle frame = sheet.Frame(1, 4, 0, beat);
		batch.Draw(sheet, center, frame, Color.White * spread, 0f, frame.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
	}
}

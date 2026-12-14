using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon.Ui;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The two walls of the arena: a curtain of energy, woven strands, rising runes and floating mana crystals.
public class EterniaBarriers : ModSystem
{
	private const float Above = 1600f, Near = 220f;
	private const int RuneGap = 46, CrystalGap = 208;
	private static readonly Color Flame = new(255, 120, 50), Gold = new(255, 210, 110), Violet = new(200, 110, 255), Blue = new(110, 190, 255);

	// Set when someone touches a wall, which flares for a moment.
	internal static int Flash;

	public override void PostUpdateEverything() {
		if (Flash > 0) Flash--;
	}

	public override void PostDrawTiles() {
		Rectangle area = EterniaArena.Area;
		if (!DD2Event.Ongoing || area.IsEmpty) return;
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		Wall(Main.spriteBatch, area, area.Left);
		Wall(Main.spriteBatch, area, area.Right);
		Main.spriteBatch.End();
	}

	private static void Wall(SpriteBatch sb, Rectangle area, int x) {
		if (x < Main.screenPosition.X - 100f || x > Main.screenPosition.X + Main.screenWidth + 100f) return;
		float top = Math.Max(area.Top - Above, Main.screenPosition.Y - 60f);
		float bottom = Math.Min(area.Bottom, Main.screenPosition.Y + Main.screenHeight + 60f);
		if (bottom <= top) return;
		float near = MathHelper.Clamp(1f - Math.Abs(Main.LocalPlayer.Center.X - x) / Near, 0f, 1f);
		float glow = 1f + near * 0.6f + Flash / 20f;
		float time = Main.GameUpdateCount;
		Vector2 At(float y, float off = 0f) => new Vector2(x + off, y) - Main.screenPosition;

		VfxArt.Line(sb, At(top), At(bottom), Flame, 70f, 0.22f * glow);
		VfxArt.Line(sb, At(top), At(bottom), Gold, 26f, 0.35f * glow);
		VfxArt.Line(sb, At(top), At(bottom), Color.White, 6f, 0.55f * glow);
		Strands(sb, x, top, bottom, time, glow);
		Runes(sb, x, top, bottom, time, glow);
		Crystals(sb, x, top, bottom, time, glow);
		Emblem(sb, x, time, glow);
	}

	// Two strands of light crossing each other all the way up.
	private static void Strands(SpriteBatch sb, int x, float top, float bottom, float time, float glow) {
		const float Step = 14f;
		float start = MathF.Floor(top / Step) * Step;
		for (int side = -1; side <= 1; side += 2) {
			Vector2 last = Point(start);
			for (float y = start + Step; y <= bottom; y += Step) {
				Vector2 next = Point(y);
				VfxArt.Line(sb, last - Main.screenPosition, next - Main.screenPosition, side < 0 ? Violet : Blue, 7f, 0.75f * glow);
				last = next;
			}
			Vector2 Point(float y) => new(x + side * MathF.Sin(y * 0.035f + time * 0.06f) * 16f, y);
		}
	}

	private static void Runes(SpriteBatch sb, int x, float top, float bottom, float time, float glow) {
		float climb = time * 0.6f % RuneGap;
		for (float y = MathF.Floor(top / RuneGap) * RuneGap - climb; y <= bottom; y += RuneGap) {
			int index = (int)((y + time * 0.6f) / RuneGap);
			float pulse = 0.6f + 0.4f * MathF.Sin(time * 0.08f + index * 1.3f);
			Vector2 at = new Vector2(x + (index % 2 == 0 ? -26f : 26f), y) - Main.screenPosition;
			MoonRunes.Glyph(sb, Math.Abs(index), at, (Color.Lerp(Violet, Gold, pulse) with { A = 0 }) * MathHelper.Clamp(pulse * glow, 0f, 1f));
		}
	}

	// The army's own mana crystals, floating at fixed heights along the wall.
	private static void Crystals(SpriteBatch sb, int x, float top, float bottom, float time, float glow) {
		Main.instance.LoadItem(ItemID.DD2EnergyCrystal);
		Texture2D crystal = TextureAssets.Item[ItemID.DD2EnergyCrystal].Value;
		Rectangle frame = Main.itemAnimations[ItemID.DD2EnergyCrystal]?.GetFrame(crystal) ?? crystal.Frame();
		for (float y = MathF.Floor(top / CrystalGap) * CrystalGap; y <= bottom; y += CrystalGap) {
			Vector2 at = new Vector2(x, y + MathF.Sin(time * 0.05f + y) * 6f) - Main.screenPosition;
			VfxArt.Flare(sb, at, Blue, 0f, new Vector2(64f), 0.55f * glow);
			sb.Draw(crystal, at, frame, Color.White, 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}
	}

	// A turning seal where the wall meets the floor.
	private static void Emblem(SpriteBatch sb, int x, float time, float glow) {
		Vector2 foot = BossPatternNPC.Ground(new Vector2(x, EterniaArena.Area.Center.Y)) - Main.screenPosition;
		VfxArt.Flare(sb, foot, Gold, 0f, new Vector2(150f, 46f), 0.6f * glow);
		for (int i = 0; i < 9; i++) {
			Vector2 ring = (time * 0.02f + i * MathHelper.TwoPi / 9f).ToRotationVector2();
			MoonRunes.Glyph(sb, i, foot + ring * new Vector2(46f, 12f) - new Vector2(0f, 8f), (Gold with { A = 0 }) * 0.9f);
		}
	}
}

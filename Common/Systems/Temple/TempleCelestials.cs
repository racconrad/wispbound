using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.Systems.Temple;

/// <summary>
/// The sanctum's pillars and, over them, the game's own sun and moon: dead grey until their key is in, blazing
/// afterwards. The unlock takes them up over the altar.
/// </summary>
public class TempleCelestials : ModSystem
{
	internal static readonly Color Gold = new(255, 190, 60), Blue = new(110, 170, 255);

	internal static Vector2 AltarCenter => new((TempleSeal.Altar.X + 1.5f) * 16f, (TempleSeal.Altar.Y + 1f) * 16f);

	private const float Gap = 16f;
	private static readonly float?[] foot = new float?[2];

	// Both rest the same gap over their pillars, which stand on the floor five tiles under the altar's top.
	internal static Vector2 Rest(bool moon) => new(AltarCenter.X + (moon ? 1 : -1) * TemplePillars.Apart * 16f,
		(TempleSeal.Altar.Y + 5) * 16f - TemplePillarArt.Height - Gap - Foot(moon));

	private static Texture2D Art(bool moon) => moon ? TextureAssets.Moon[0].Value : TextureAssets.Sun.Value;

	private static Rectangle Frame(bool moon, Texture2D texture) =>
		moon ? new Rectangle(0, 0, texture.Width, texture.Width) : texture.Bounds;

	// How far the drawn disc reaches under its centre; the textures carry different margins.
	private static float Foot(bool moon) {
		if (foot[moon ? 1 : 0] is { } known)
			return known;
		Texture2D texture = Art(moon);
		Rectangle frame = Frame(moon, texture);
		var pixels = new Color[frame.Width * frame.Height];
		texture.GetData(0, frame, pixels, 0, pixels.Length);
		int row = pixels.Length - 1;
		while (row > 0 && pixels[row].A < 64)
			row--;
		return (float)(foot[moon ? 1 : 0] = row / frame.Width + 1 - frame.Height / 2f);
	}

	private static bool Lit(bool moon) => TempleSeal.Inserted(moon) && TemplePillarArt.Age(moon) >= TemplePillarArt.Ignite;

	// Drawn before the NPCs, so neither the Golem nor the player ever stands behind them.
	public override void Load() => On_Main.DoDraw_DrawNPCsOverTiles += DrawSanctum;

	public override void ClearWorld() => TemplePillarArt.Forget();

	internal static bool Near => TempleSeal.Altar != Point.Zero
		&& Vector2.Distance(Main.LocalPlayer.Center, AltarCenter) < 90 * 16f;

	public override void PostUpdateEverything() {
		if (Main.dedServ || !Near)
			return;
		foreach (bool moon in new[] { false, true }) {
			TemplePillarArt.Update(moon);
			if (Lit(moon))
				Lighting.AddLight(TempleUnlock.Position(moon), (moon ? Blue : Gold).ToVector3() * 0.8f);
		}
	}

	private static void DrawSanctum(On_Main.orig_DoDraw_DrawNPCsOverTiles orig, Main self) {
		if (Near)
			Sanctum();
		orig(self);
	}

	private static void Sanctum() {
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState,
			DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		TemplePillarArt.Draw(false);
		TemplePillarArt.Draw(true);
		if (TempleUnlock.Eclipsed)
			Eclipse(TempleUnlock.Meeting);
		else {
			Body(TempleUnlock.Position(false), false);
			Body(TempleUnlock.Position(true), true);
		}
		TempleUnlock.DrawBurst();
		Main.spriteBatch.End();
	}

	private static void Body(Vector2 world, bool moon) {
		bool lit = Lit(moon);
		Vector2 at = world - Main.screenPosition + new Vector2(0f, (float)Math.Sin(Main.GameUpdateCount * 0.03f + (moon ? 2f : 0f)) * 3f);
		Color color = moon ? Blue : Gold;
		if (lit) {
			VfxArt.Flare(Main.spriteBatch, at, color, 0f, new Vector2(moon ? 190f : 260f), 0.7f);
			Rays(at, color, moon ? 34f : 62f, moon ? 70f : 110f, 0.55f, moon ? -1f : 1f);
		}
		Texture2D texture = Art(moon);
		Rectangle frame = Frame(moon, texture);
		Main.spriteBatch.Draw(texture, at.Floor(), frame, lit ? Color.White : new Color(62, 56, 74), 0f, frame.Size() / 2f, 1f,
			SpriteEffects.None, 0f);
	}

	private static void Eclipse(Vector2 world) {
		Vector2 at = world - Main.screenPosition;
		float pulse = 1f + 0.12f * (float)Math.Sin(Main.GameUpdateCount * 0.25f);
		VfxArt.Flare(Main.spriteBatch, at, Gold, 0f, new Vector2(420f * pulse), 0.8f);
		Rays(at, Gold, 44f, 190f * pulse, 0.8f, 1f);
		Rays(at, Blue, 40f, 130f * pulse, 0.7f, -1.6f);
		VfxArt.SoftRing(Main.spriteBatch, at, Color.White, 40f * pulse, 6f, 1f, 0f, Vector2.One);
		Texture2D texture = TextureAssets.Sun3.Value;
		Main.spriteBatch.Draw(texture, at.Floor(), null, Color.White, 0f, texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}

	private static void Rays(Vector2 at, Color color, float from, float to, float strength, float turn) {
		for (int i = 0; i < 12; i++) {
			Vector2 way = (Main.GameUpdateCount * 0.008f * turn + i * MathHelper.TwoPi / 12f).ToRotationVector2();
			VfxArt.Beam(Main.spriteBatch, at + way * from, at + way * (i % 2 == 0 ? to : to * 0.7f), color, 9f, strength);
		}
	}
}

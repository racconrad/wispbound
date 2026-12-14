using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Systems.Temple;

/// <summary>
/// The two carved pillars and their waking: the keyhole takes the key, light runs up and down the inlay, the emblem
/// flares and the sun or moon above catches.
/// </summary>
internal static class TemplePillarArt
{
	public const int Width = 128, Height = 170;
	/// <summary>Ticks after the key until the celestial above lights.</summary>
	public const int Ignite = 90;
	// Art rows (2 game pixels each) of the keyhole and the emblem, and the ticks the keyhole holds the light.
	private const int KeyRow = 57, EmblemRow = 36, Charge = 20;
	private static readonly uint[] woke = new uint[2];

	public static void Wake(bool moon) => woke[moon ? 1 : 0] = Math.Max(1u, Main.GameUpdateCount);

	public static void Forget() => Array.Clear(woke);

	/// <summary>Ticks since the key went in; endless for keys that were already there when the world loaded.</summary>
	public static int Age(bool moon) =>
		woke[moon ? 1 : 0] == 0 ? int.MaxValue : (int)(Main.GameUpdateCount - woke[moon ? 1 : 0]);

	private static Vector2 TopLeft(bool moon) => new(
		TempleCelestials.AltarCenter.X + (moon ? 1 : -1) * TemplePillars.Apart * 16f - Width / 2,
		(TempleSeal.Altar.Y + 5) * 16f - Height);

	public static Vector2 Keyhole(bool moon) => TopLeft(moon) + new Vector2(Width / 2, KeyRow * 2);

	private static Vector2 Emblem(bool moon) => TopLeft(moon) + new Vector2(Width / 2, EmblemRow * 2);

	public static void Update(bool moon) {
		if (!TempleSeal.Inserted(moon))
			return;
		Color color = moon ? TempleCelestials.Blue : TempleCelestials.Gold;
		int age = Age(moon);
		if (age > Charge)
			Lighting.AddLight(Emblem(moon), color.ToVector3() * 0.6f);
		if (age == Charge + KeyRow - EmblemRow) {
			SoundEngine.PlaySound(SoundID.Item29, Emblem(moon));
			VfxShake.Cue(Emblem(moon));
			new RingParticle(Emblem(moon), color, 8f, 96f, 30).Emit();
		}
		// Motes climbing from the capital to wake what floats above.
		if (age is > Charge + KeyRow && age < Ignite)
			new RoundGlowParticle(TopLeft(moon) + new Vector2(Main.rand.NextFloat(24f, Width - 24f), 6f),
				new Vector2(0f, -Main.rand.NextFloat(2f, 4f)), color, 0.5f, 24).Emit();
		if (age == Ignite) {
			Vector2 at = TempleCelestials.Rest(moon);
			SoundEngine.PlaySound(SoundID.Item45, at);
			new RingParticle(at, color, 10f, 150f, 36).Emit();
			PartVfx.Boon(new Rectangle((int)at.X - 56, (int)at.Y - 56, 112, 112), color);
		}
	}

	public static void Draw(bool moon) {
		string path = "Wispbound/Content/Tiles/Temple/" + (moon ? "Moon" : "Sun") + "Pillar";
		Texture2D art = ModContent.Request<Texture2D>(path + "Art", AssetRequestMode.ImmediateLoad).Value;
		Vector2 corner = TopLeft(moon);
		// Cut in tile-sized pieces so the temple's darkness falls on it like on any wall.
		for (int x = 0; x < Width; x += 16)
			for (int y = 0; y < Height; y += 16) {
				var piece = new Rectangle(x, y, 16, Math.Min(16, Height - y));
				Vector2 at = corner + new Vector2(x, y);
				Main.spriteBatch.Draw(art, at - Main.screenPosition, piece,
					Lighting.GetColor((int)((at.X + 8f) / 16f), (int)((at.Y + 8f) / 16f)));
			}
		if (TempleSeal.Inserted(moon))
			Glow(moon, ModContent.Request<Texture2D>(path + "Glow", AssetRequestMode.ImmediateLoad).Value);
	}

	private static void Glow(bool moon, Texture2D glow) {
		int age = Age(moon), reach = age == int.MaxValue ? int.MaxValue : age - Charge;
		float breathe = 0.88f + 0.12f * (float)Math.Sin(Main.GameUpdateCount * 0.04f + (moon ? 2f : 0f));
		Vector2 corner = TopLeft(moon) - Main.screenPosition;
		for (int row = 0; row < Height / 2; row++) {
			int far = Math.Abs(row - KeyRow);
			// Before it sets off, the light trembles in the keyhole.
			bool charging = reach < 0 && far <= 6;
			if (far > reach && !charging)
				continue;
			var line = new Rectangle(0, row * 2, Width, 2);
			Vector2 at = corner + new Vector2(0f, row * 2);
			Main.spriteBatch.Draw(glow, at, line, Color.White * (charging ? Main.rand.NextFloat(0.3f, 1f) : breathe));
			float flash = charging || reach == int.MaxValue ? 0f : 1f - (reach - far) / 18f;
			// No alpha adds on top: the leading edge burns white.
			if (flash > 0f)
				Main.spriteBatch.Draw(glow, at, line, new Color(255, 255, 255, 0) * flash);
		}
		Color color = moon ? TempleCelestials.Blue : TempleCelestials.Gold;
		int since = reach == int.MaxValue ? int.MaxValue : reach - (KeyRow - EmblemRow);
		if (since < 0)
			return;
		float burst = Math.Max(0f, 1f - since / 40f);
		VfxArt.Flare(Main.spriteBatch, Emblem(moon) - Main.screenPosition, color, 0f,
			new Vector2(90f + 190f * burst), 0.25f * breathe + 0.75f * burst);
		if (burst > 0f)
			VfxArt.SoftRing(Main.spriteBatch, Emblem(moon) - Main.screenPosition, Color.White,
				20f + 70f * (1f - burst), 4f, burst, 0f, Vector2.One);
	}
}

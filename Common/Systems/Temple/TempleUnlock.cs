using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Systems.Temple;

/// <summary>
/// The temple waking: it shakes and sheds its dust, goes dark, sends the sun and the moon circling into an eclipse
/// over the altar and lowers their light into it.
/// </summary>
public class TempleUnlock : ModSystem
{
	// Ticks: they lift off, circle, meet; then the beam reaches down, holds and fades.
	private const int Rise = 90, Orbit = 190, Meet = 430, Beam = 550, Impact = 610, Fade = 790, Over = 850, Length = 970;
	private const float Ring = 170f, Turns = 2.5f;
	private static int tick = -1;

	public static bool Running => tick >= 0;
	/// <summary>From the first tremor until the light strikes the altar.</summary>
	public static bool Dark => tick is >= 40 and < Fade;
	/// <summary>From 0 at the first tremor to 1 when the light strikes.</summary>
	public static float Charge => MathHelper.Clamp((tick - 40f) / (Impact - 40f), 0f, 1f);
	public static bool Eclipsed => tick is >= Meet and < Over;
	public static Vector2 Meeting => TempleCelestials.AltarCenter - new Vector2(0f, 19 * 16f);

	public static Vector2 Position(bool moon) {
		Vector2 rest = TempleCelestials.Rest(moon);
		if (tick < Rise)
			return rest;
		float side = moon ? 1f : -1f;
		if (tick < Orbit) {
			float lift = MathHelper.SmoothStep(0f, 1f, (tick - Rise) / (float)(Orbit - Rise));
			return Vector2.Lerp(rest, Meeting + new Vector2(side * Ring, 0f), lift);
		}
		if (tick < Meet) {
			// Opposite each other, ever faster and closer.
			float t = (tick - Orbit) / (float)(Meet - Orbit);
			Vector2 arm = new Vector2(side * Ring * (1f - t * t * t), 0f).RotatedBy(MathHelper.TwoPi * Turns * t * t);
			return Meeting + arm * new Vector2(1f, 0.6f);
		}
		// Back to their pillars once the eclipse breaks.
		float back = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((tick - Over) / (float)(Length - Over), 0f, 1f));
		return Vector2.Lerp(Meeting, rest, back) - new Vector2(0f, (float)Math.Sin(back * MathHelper.Pi) * 70f);
	}

	/// <summary>The key turns: the pillar starts waking.</summary>
	public static void Inserted(bool moon) {
		if (Main.dedServ)
			return;
		TemplePillarArt.Wake(moon);
		SoundEngine.PlaySound(SoundID.Unlock, TemplePillarArt.Keyhole(moon));
		new RingParticle(TemplePillarArt.Keyhole(moon), moon ? TempleCelestials.Blue : TempleCelestials.Gold, 6f, 56f, 24).Emit();
	}

	public static void Start() {
		if (Main.dedServ || !TempleCelestials.Near)
			return;
		tick = 0;
		Main.NewText(Language.GetTextValue("Mods.Wispbound.Temple.Opened"), TempleCelestials.Gold);
	}

	public override void ClearWorld() => tick = -1;

	public override void PostUpdateEverything() {
		if (Main.dedServ)
			return;
		// The altar shows it can be called on from the moment the two meet, until the Golem stands.
		if (TempleSeal.Open && TempleCelestials.Near && tick is < 0 or >= Meet && !NPC.AnyNPCs(NPCID.Golem))
			TempleAltarGlow.Shimmer();
		if (tick < 0)
			return;
		Vector2 altar = TempleCelestials.AltarCenter;
		if (tick < Impact) {
			// The tremor grows until the light strikes.
			if (tick % 24 == 0) {
				VfxShake.At(altar, 2.5f + 4f * tick / Impact, 0.2f, 2400f);
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.85f, Volume = 0.5f }, altar);
			}
			Rubble(altar, tick < Rise ? 6 : 3);
		}
		else if (tick < Fade && tick % 20 == 0) {
			VfxShake.At(altar, 2f, 0.2f, 2400f);
			new RingParticle(altar, TempleCelestials.Gold, 8f, 150f, 30).Emit();
		}
		if (tick is > Orbit and < Meet && tick % 2 == 0)
			foreach (bool moon in new[] { false, true })
				new RoundGlowParticle(Position(moon), Vector2.Zero, moon ? TempleCelestials.Blue : TempleCelestials.Gold, 0.7f, 30).Emit();
		if (tick is > Orbit and < Meet && HalfTurns(tick) != HalfTurns(tick - 1)) {
			// A whoosh each half turn: they come faster as the two close in.
			float closing = (tick - Orbit) / (float)(Meet - Orbit);
			SoundEngine.PlaySound(SoundID.Item7 with { Pitch = -0.6f + closing, Volume = 0.7f }, Meeting);
		}
		if (tick is >= Impact and < Fade && (tick - Impact) % 24 == 0)
			SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.7f, Volume = 0.8f }, altar);
		if (tick == Rise)
			SoundEngine.PlaySound(SoundID.Item113 with { Pitch = -0.5f }, altar);
		if (tick == Meet) {
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.4f }, Meeting);
			SoundEngine.PlaySound(SoundID.Item62 with { Pitch = -0.5f, Volume = 0.8f }, Meeting);
			TempleAltarGlow.Kindle();
		}
		if (tick == Beam)
			SoundEngine.PlaySound(SoundID.Item162 with { Pitch = -0.6f }, Meeting);
		if (tick == Impact)
			Strike(altar);
		if (++tick >= Length)
			tick = -1;
	}

	private static int HalfTurns(int at) {
		float t = (at - Orbit) / (float)(Meet - Orbit);
		return (int)(2f * Turns * t * t);
	}

	// Dust and grit shaken off the roof.
	private static void Rubble(Vector2 altar, int count) {
		for (int i = 0; i < count; i++) {
			var at = new Vector2(altar.X + Main.rand.NextFloat(-640f, 640f), altar.Y);
			int x = (int)(at.X / 16f), y = (int)(at.Y / 16f) - 3;
			while (y > TempleSeal.Altar.Y - 45 && !WorldGen.SolidTile(x, y))
				y--;
			Dust dust = Dust.NewDustPerfect(new Vector2(at.X, y * 16f + 18f), Main.rand.NextBool() ? DustID.Stone : DustID.t_Golden,
				new Vector2(0f, Main.rand.NextFloat(1f, 4f)), 0, default, Main.rand.NextFloat(1f, 1.8f));
			dust.noGravity = false;
		}
	}

	private static void Strike(Vector2 altar) {
		VfxShake.BossDeath(altar);
		SoundEngine.PlaySound(SoundID.Item162, altar);
		for (int i = 0; i < 4; i++) {
			Color color = i % 2 == 0 ? TempleCelestials.Gold : TempleCelestials.Blue;
			new RingParticle(altar, color, 8f, 180f + i * 110f, 40 + i * 12).Emit();
		}
		// A wave of dust running out along the floor.
		for (int x = -40; x <= 40; x++)
			Dust.NewDustPerfect(altar + new Vector2(x * 16f, 64f), DustID.GoldFlame,
				new Vector2(x * 0.04f, -Main.rand.NextFloat(2f, 6f)), 0, default, 1.7f).noGravity = true;
		Main.NewText(Language.GetTextValue("Mods.Wispbound.Temple.Verse"), TempleCelestials.Gold);
	}

	/// <summary>The single beam from the eclipse into the altar, drawn with the celestials.</summary>
	internal static void DrawBurst() {
		if (tick is < Beam or >= Over)
			return;
		float reach = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((tick - Beam) / (float)(Impact - Beam), 0f, 1f));
		float fade = 1f - MathHelper.Clamp((tick - Fade) / (float)(Over - Fade), 0f, 1f);
		float width = fade * (1f + 0.08f * (float)Math.Sin(tick * 0.3f));
		Vector2 tip = Vector2.Lerp(Meeting, TempleCelestials.AltarCenter, reach);
		Vector2 from = Meeting - Main.screenPosition, to = tip - Main.screenPosition;
		VfxArt.Beam(Main.spriteBatch, from, to, TempleCelestials.Gold, 100f * width, fade);
		VfxArt.Beam(Main.spriteBatch, from, to, Color.White, 36f * width, fade);
		if (tick >= Impact)
			DangerGlow.Halo(TempleCelestials.AltarCenter, TempleCelestials.Gold, 440f * width);
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The sparks over an altar that is ready for the Golem.</summary>
internal static class TempleAltarGlow
{
	public static void Kindle() {
		Vector2 altar = TempleCelestials.AltarCenter;
		SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.3f }, altar);
		new RingParticle(altar, TempleCelestials.Gold, 6f, 110f, 30).Emit();
		for (int i = 0; i < 40; i++)
			new SparkParticle(altar, Main.rand.NextVector2Circular(6f, 4f) - Vector2.UnitY, TempleCelestials.Gold,
				1f, Main.rand.Next(30, 60), 0.93f).Emit();
	}

	public static void Shimmer() {
		Vector2 altar = TempleCelestials.AltarCenter;
		float pulse = 0.8f + 0.2f * (float)System.Math.Sin(Main.GameUpdateCount * 0.08f);
		Lighting.AddLight(altar, 1.2f * pulse, 0.85f * pulse, 0.35f * pulse);
		if (Main.GameUpdateCount % 140 == 0)
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.5f, Volume = 0.2f, PitchVariance = 0.2f }, altar);
		Color color = Main.rand.NextBool(4) ? TempleCelestials.Blue : TempleCelestials.Gold;
		if (Main.GameUpdateCount % 3 == 0)
			new RoundGlowParticle(altar + new Vector2(Main.rand.NextFloat(-28f, 28f), Main.rand.NextFloat(0f, 14f)),
				new Vector2(0f, -Main.rand.NextFloat(0.6f, 2f)), color, 0.45f, 50).Emit();
		// Twinkles that flash in place around the stone.
		if (Main.rand.NextBool(5))
			Dust.NewDustPerfect(altar + Main.rand.NextVector2Circular(40f, 24f), DustID.GoldCoin, Vector2.Zero, 0, default, 1.3f)
				.noGravity = true;
	}
}

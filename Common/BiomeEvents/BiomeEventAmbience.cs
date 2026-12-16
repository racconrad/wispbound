using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.BiomeEvents;

// The air of the event around the screen: its matter drifting by, lights, haze and, underground, the shaking.
public class BiomeEventAmbience : ModPlayer
{
	private BiomeEvent seen;

	public override void PostUpdate() {
		if (Main.dedServ || Player.whoAmI != Main.myPlayer) return;
		BiomeEvent kind = BiomeEventSystem.Active;
		if (kind == BiomeEvent.None || BiomeEventTable.For(Player) != kind) {
			seen = BiomeEvent.None;
			return;
		}
		EventLook look = BiomeEventTable.Look(kind);
		if (seen != kind) Arrive(look);
		seen = kind;
		if (!Effects.Ambient) return;
		for (int i = 0; i < 4; i++)
			if (Open(out Vector2 at))
				Dust.NewDustPerfect(at, look.Dust, look.Drift * Main.rand.NextFloat(0.6f, 1.3f), 80, default, Main.rand.NextFloat(0.9f, 1.5f)).noGravity = true;
		if (Main.rand.NextBool(3) && Open(out Vector2 mote)) {
			Color color = kind == BiomeEvent.PrismFall ? Main.hslToRgb(Main.rand.NextFloat(), 0.9f, 0.7f) : look.Mote;
			new GlowParticle(mote, look.Drift * 0.3f + Main.rand.NextVector2Circular(0.5f, 0.5f), color, 0.35f, 90, 0.99f, 0f).Emit();
		}
		if (Main.rand.NextBool(10) && Open(out Vector2 haze))
			new SmokeParticle(haze, look.Drift * 0.15f, look.Haze, 0.6f, 2.2f, 90, 0.99f).Emit();
		if (kind == BiomeEvent.Tremor && Main.GameUpdateCount % 200 == 0) {
			VfxShake.At(Player.Center, 4f);
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.3f, Pitch = -0.8f }, Player.Center);
		}
		if (kind == BiomeEvent.BloodPulse && Main.GameUpdateCount % 100 is 0 or 16)
			SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.25f, Pitch = -1f });
	}

	private void Arrive(EventLook look) {
		SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.4f }, Player.Center);
		new RingParticle(Player.Center, look.Mote, 20f, 380f, 50).Emit(600f);
	}

	private bool Open(out Vector2 at) {
		at = Main.screenPosition + new Vector2(Main.rand.NextFloat(-80f, Main.screenWidth + 80f), Main.rand.NextFloat(-60f, Main.screenHeight));
		return WorldGen.InWorld((int)(at.X / 16f), (int)(at.Y / 16f), 2) && !WorldGen.SolidTile(at.ToTileCoordinates());
	}
}

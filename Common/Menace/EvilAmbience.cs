using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Menace;

/// <summary>Underground, the corruption breathes spores and the crimson drips and beats.</summary>
public class EvilAmbience : ModPlayer
{
	private const int Heartbeat = 100;

	public override void PostUpdate() {
		if (Main.dedServ || Player.whoAmI != Main.myPlayer || !Effects.Ambient || Player.Center.Y < Main.worldSurface * 16.0) return;
		if (Player.ZoneCorrupt) Spores();
		else if (Player.ZoneCrimson) Blood();
	}

	private Vector2 Around() => Player.Center + new Vector2(Main.rand.NextFloat(-700f, 700f), Main.rand.NextFloat(-420f, 420f));

	private static bool Open(Vector2 at) => !WorldGen.SolidTile(at.ToTileCoordinates());

	// Motes rise, and now and then a dark breath comes off the walls.
	private void Spores() {
		Vector2 at = Around();
		if (Open(at) && Main.rand.NextBool(3))
			new GlowParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.3f, 0.9f)),
				new Color(165, 90, 255), 0.35f, 90, 0.99f, -0.004f).Emit();
		if (Open(at) && Main.rand.NextBool(24))
			new SmokeParticle(at, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -0.2f), new Color(50, 30, 75), 0.4f, 1.6f, 80, 0.98f).Emit();
		if (Main.rand.NextBool(700)) SoundEngine.PlaySound(SoundID.Zombie8 with { Volume = 0.2f, Pitch = -0.8f }, at);
	}

	// Drops fall from above to the beat of something very big.
	private void Blood() {
		Vector2 at = Around();
		if (Open(at) && Main.rand.NextBool(3))
			Dust.NewDustPerfect(at, DustID.Blood, new Vector2(0f, Main.rand.NextFloat(2f, 4f)), 40, default, 1.2f);
		if (Open(at) && Main.rand.NextBool(30))
			new SmokeParticle(at, Vector2.Zero, new Color(90, 20, 30), 0.4f, 1.4f, 70, 0.98f).Emit();
		ulong beat = Main.GameUpdateCount % Heartbeat;
		if (beat is 0 or 16) SoundEngine.PlaySound(SoundID.Item1 with { Volume = beat == 0 ? 0.25f : 0.16f, Pitch = -1f });
	}
}

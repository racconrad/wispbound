using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Common.Larp;

// Each joke penalty gets its own look and sound; all of it local, so a dedicated server skips it.
internal static class LarpCues
{
	// A foam sword hitting a head: stars and a squeak.
	public static void Bonk(Vector2 at) {
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item16 with { Pitch = 0.9f }, at);
		for (int i = 0; i < 14; i++)
			Dust.NewDustPerfect(at, DustID.YellowStarDust, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(2f, 5f), 0, default, 1.4f).noGravity = true;
	}

	// Smoke rising from the weapon.
	public static void Smoke(Vector2 at) {
		if (Main.dedServ) return;
		for (int i = 0; i < 10; i++)
			Dust.NewDustPerfect(at + Main.rand.NextVector2Circular(8f, 4f), DustID.Smoke, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), -Main.rand.NextFloat(1f, 2.5f)), 120, Color.DimGray, 1.8f).noGravity = true;
	}

	public static void Question(Vector2 at) {
		if (!Main.dedServ) CombatText.NewText(new Rectangle((int)at.X, (int)at.Y, 1, 1), Color.Yellow, "?");
	}

	public static void Glow(Vector2 at) {
		if (!Main.dedServ)
			Dust.NewDustPerfect(at + Main.rand.NextVector2Circular(14f, 22f), DustID.GoldFlame, new Vector2(0f, -1.5f), 0, default, 1.3f).noGravity = true;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Luminance.Core.Graphics;

namespace Wispbound.Common.Vfx.Kit;

// Shared ScreenShakeSystem wrappers replacing manual camera modifiers; client-only and distance-tapered.
public static class VfxShake
{
	public static void At(Vector2 center, float strength, float dissipation = 0.28f, float maxDistance = 1400f) {
		if (Main.dedServ || Main.gameMenu || strength <= 0f || !Config.Effects.ScreenShake) return;
		ScreenShakeSystem.StartShakeAtPoint(center, strength, MathHelper.TwoPi, null, dissipation, maxDistance, maxDistance * 0.55f);
	}

	public static void Directional(Vector2 center, Vector2 direction, float strength, float variance = 0.45f, float dissipation = 0.3f) {
		if (Main.dedServ || Main.gameMenu || strength <= 0f || !Config.Effects.ScreenShake) return;
		Vector2 dir = direction.SafeNormalize(Vector2.UnitY);
		ScreenShakeSystem.StartShakeAtPoint(center, strength, variance, dir, dissipation, 1450f, 800f);
	}

	public static void BossIntro(Vector2 center) => At(center, 5.5f, 0.22f, 1800f);
	public static void BossPhase(Vector2 center) => At(center, 8.5f, 0.25f, 1800f);
	public static void HeavySlam(Vector2 center) => Directional(center, Vector2.UnitY, 7f, 0.35f, 0.32f);
	public static void BossDeath(Vector2 center) => At(center, 11.5f, 0.22f, 2000f);
	// A beat in the middle of a boss fight: a slam, a dash end, a big projectile landing.
	public static void Cue(Vector2 center) => At(center, 3.5f, 0.3f, 1300f);
}

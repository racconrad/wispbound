using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// The camera leans a little toward the boss while it winds up. Only for players near it, and always gliding.
public class BossStageCamera : ModSystem
{
	private const float Near = 600f, Far = 1100f, Lean = 0.25f, MaxLean = 160f, Glide = 0.04f;
	private Vector2 offset;

	// 1 next to the boss, fading to 0, so a player who is far away sees nothing of its attack effects.
	public static float Presence(Vector2 boss) => Utils.GetLerpValue(Far, Near, Main.LocalPlayer.Distance(boss), true);

	public override void OnWorldUnload() => offset = Vector2.Zero;

	public override void ModifyScreenPosition() {
		offset = Vector2.Lerp(offset, Wanted(), Glide);
		Main.screenPosition += offset;
	}

	private static Vector2 Wanted() {
		if (!ModContent.GetInstance<WispboundClientConfig>().BossAttackCamera) return Vector2.Zero;
		foreach (Projectile projectile in Main.ActiveProjectiles) {
			if (projectile.ModProjectile is not BossStage stage || stage.Cue != Cue.Full || stage.Age >= BossStage.Windup) continue;
			Vector2 lean = (projectile.Center - Main.LocalPlayer.Center) * Lean * Presence(projectile.Center);
			return lean.Length() > MaxLean ? Vector2.Normalize(lean) * MaxLean : lean;
		}
		return Vector2.Zero;
	}
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vfx.Bosses;

// During an entrance the camera pans to the boss and back. Each client moves only its own, and only if it is near.
public sealed class BossIntroCamera : ModSystem
{
	private const float Range = 1500f, PanTicks = 45f, Follow = 0.12f;
	private float pan;
	private Vector2 focus;

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void OnWorldUnload() => pan = 0f;

	public override void ModifyScreenPosition() {
		NPC boss = BossIntroSystem.Showing;
		bool watch = boss != null && ModContent.GetInstance<WispboundClientConfig>().BossIntroCamera
			&& !Main.LocalPlayer.dead && Main.LocalPlayer.Distance(boss.Center) <= Range;
		// followed softly, so a boss that teleports does not yank the view with it
		if (watch) focus = pan > 0f ? Vector2.Lerp(focus, boss.Center, Follow) : boss.Center;
		pan = Math.Clamp(pan + (watch ? 1f : -1f) / PanTicks, 0f, 1f);
		if (pan <= 0f) return;
		Vector2 centered = focus - new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
		Main.screenPosition = Vector2.Lerp(Main.screenPosition, centered, MathHelper.SmoothStep(0f, 1f, pan));
	}
}

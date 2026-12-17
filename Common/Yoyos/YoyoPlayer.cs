using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Yoyos;

// Loops: one charge for every shot a yoyo deflects.
public class YoyoPlayer : ModPlayer
{
	public int Loops;
	private int idle;

	public bool Full => Loops >= YoyoRules.MaxCharges;

	public override void PostUpdate() {
		if (Loops == 0) return;
		bool thrown = false;
		foreach (Projectile projectile in Main.ActiveProjectiles)
			if (projectile.owner == Player.whoAmI && YoyoRules.IsYoyo(projectile)) { thrown = true; break; }
		idle = thrown ? 0 : idle + 1;
		if (idle > YoyoRules.IdleLimit) Loops = idle = 0;
	}

	public override void OnRespawn() => Loops = idle = 0;
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Geode;

namespace Wispbound.Content.Projectiles.Geode;

public class StoneflowerBloom : ModPlayer
{
	private const int BloomTicks = 480;
	private int bloomTimer;

	public override void UpdateDead() => bloomTimer = 0;

	public override void PostUpdate() {
		if (Player.whoAmI != Main.myPlayer)
			return;

		int type = ModContent.ProjectileType<StoneflowerPetal>();
		if (!Player.HasBuff<StoneflowerBuff>() || Player.ownedProjectileCounts[type] < 5) {
			bloomTimer = 0;
			return;
		}
		if (++bloomTimer < BloomTicks)
			return;

		bloomTimer = 0;
		Vector2 offset = Main.MouseWorld - Player.Center;
		Vector2 target = offset.LengthSquared() > 640f * 640f ? Player.Center + offset.SafeNormalize(Vector2.UnitX) * 640f : Main.MouseWorld;
		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner == Player.whoAmI && shot.ModProjectile is StoneflowerPetal petal)
				petal.Bloom(target);
		}
		SoundEngine.PlaySound(SoundID.Item29, Player.Center);
	}
}

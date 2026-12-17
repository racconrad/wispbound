using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// The One-Eyed Likho: an eye opens, and whoever moves under it gets hurt.
public class LikhoEye : BossTrick
{
	private const int Watches = 110;
	private const float Sight = 1100f;

	protected override int Warn => 60;
	protected override int Life => 60 + Watches;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.PhantasmalEye}";

	public override bool? CanDamage() => false;

	public override bool ShouldUpdatePosition() => false;

	protected override void Move() {
		if (Main.dedServ) return;
		// Counted from the projectile's own timer, which the game runs identically on every client.
		int elapsed = Life - Projectile.timeLeft;
		Player player = Main.LocalPlayer;
		bool seen = player.active && !player.dead && player.Distance(Projectile.Center) < Sight;
		if (elapsed == 1 && seen)
			CombatText.NewText(player.getRect(), Color.OrangeRed, Language.GetTextValue("Mods.Wispbound.Boss.LikhoGaze"), true);
		if (elapsed == Warn) SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
		if (elapsed < Warn) return;
		Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(34f, 34f), DustID.RedTorch, Vector2.Zero, 0, default, 1.5f)
			.noGravity = true;
		if (seen && TrickMath.Caught(player.velocity.X, player.velocity.Y))
			player.Hurt(PlayerDeathReason.ByProjectile(-1, Projectile.whoAmI), Projectile.damage * 2, 0);
	}
}

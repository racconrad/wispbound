using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Baba Yaga: a circle of runes that follows the player, stops, closes and bursts.
public class LockingRune : BossTrick
{
	private const int Locks = 75, Bursts = 110;
	private const float Radius = 70f;

	protected override int Warn => Bursts;
	protected override int Life => Bursts + 14;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.RuneBlast}";

	public override bool ShouldUpdatePosition() => false;

	protected override void Move() {
		if (Age < Locks) {
			Player marked = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
			Projectile.Center = Vector2.Lerp(Projectile.Center, marked.Center, 0.14f);
			return;
		}
		if (Age == Locks) SoundEngine.PlaySound(SoundID.Item4, Projectile.Center);
		if (Age != Bursts) return;
		SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
		for (int i = 0; i < 30; i++)
			Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(7f, 7f), 0, default, 2f).noGravity = true;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
		Vector2.Distance(Projectile.Center, targetHitbox.Center.ToVector2()) < Radius;

	public override bool PreDraw(ref Color lightColor) {
		float radius = Age < Locks ? Radius : Age < Bursts ? MathHelper.Lerp(Radius, 16f, (Age - Locks) / (float)(Bursts - Locks)) : Radius;
		for (int i = 0; i < 8; i++) {
			float angle = i * MathHelper.PiOver4 + Age * 0.05f;
			Draw(Projectile.Center + angle.ToRotationVector2() * radius, angle, Age < Locks ? 0.45f : 1f);
		}
		return false;
	}
}

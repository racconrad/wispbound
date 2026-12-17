using Terraria;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A chunk the landing Custodian throws up. Two sprites, picked by projectile identity so every client agrees.
public class Rubble : BossTrick
{
	internal const float Gravity = 0.35f;

	protected override int Warn => 6;
	protected override int Life => 160;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Main.projFrames[Type] = 2;
	}

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (30, 30);
		Projectile.tileCollide = true;
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();

	public override void AI() {
		base.AI();
		Projectile.frame = Projectile.identity % 2;
	}

	protected override void Move() {
		Projectile.velocity.Y += Gravity;
		Projectile.rotation += 0.2f;
	}
}

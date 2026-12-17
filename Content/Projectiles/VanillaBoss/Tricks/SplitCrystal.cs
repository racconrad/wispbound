using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Queen Slime: a lobbed crystal that breaks into three, and each of those into three. ai[0]: generation.
public class SplitCrystal : BossTrick
{
	private const int Splits = 45, Generations = 2;

	protected override int Warn => 10;
	protected override int Life => 130;
	protected override int FramesFrom => ProjectileID.QueenSlimeGelAttack;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.QueenSlimeGelAttack}";

	protected override void Move() {
		Projectile.velocity.Y += 0.22f;
		Projectile.rotation += 0.15f;
		if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center, DustID.PinkCrystalShard, Vector2.Zero).noGravity = true;
		if (Age != Splits || Projectile.ai[0] >= Generations) return;
		if (Main.netMode != NetmodeID.MultiplayerClient)
			for (int side = -1; side <= 1; side++)
				Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center,
					new Vector2(Projectile.velocity.X + side * 3.5f, -5f), Type, Projectile.damage, 0f, Main.myPlayer, Projectile.ai[0] + 1f);
		Projectile.Kill();
	}
}

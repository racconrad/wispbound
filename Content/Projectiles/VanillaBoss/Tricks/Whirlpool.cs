using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

// Duke Fishron: a column of water that drags the player in.
public class Whirlpool : BossTrick
{
	private const float Reach = 520f;

	protected override int Warn => 60;
	protected override int Life => 260;
	protected override int FramesFrom => ProjectileID.Sharknado;

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Sharknado}";

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.width = 80;
		Projectile.height = 100;
	}

	protected override void Move() {
		if (Main.dedServ) return;
		Vector2 spray = Main.rand.NextVector2CircularEdge(1f, 1f) * (Age < Warn ? 90f : Main.rand.NextFloat(60f, 240f));
		Dust water = Dust.NewDustPerfect(Projectile.Center + spray, DustID.Water, -spray.SafeNormalize(Vector2.Zero).RotatedBy(0.9) * 4f);
		water.noGravity = true;
		if (Age < Warn) return;
		Player player = Main.LocalPlayer;
		Vector2 pull = Projectile.Center - player.Center;
		if (player.active && !player.dead && pull.Length() is > 30f and < Reach)
			// Strong enough to be felt, weak enough that a dash or wings still get away.
			player.velocity += Vector2.Normalize(pull) * new Vector2(0.22f, 0.12f);
	}

	public override bool PreDraw(ref Color lightColor) {
		float opacity = Age < Warn ? 0.3f : System.Math.Min(0.85f, Projectile.timeLeft / 30f);
		for (int i = -1; i <= 1; i++) Draw(Projectile.Center + new Vector2(0f, i * 34f), 0f, opacity);
		return false;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Boss.Mire;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A shelf that falls from above onto the mark it shadows (the mark is straight below it). ai0: ticks of warning.
public class FallingShelf : BossTrick
{
	protected override int Warn => (int)Projectile.ai[0];
	protected override int Life => 200;

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (78, 92);
		Projectile.tileCollide = true;
	}

	protected override void Move() {
		if (Age < Warn) return;
		Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 1.2f, 22f);
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		for (int i = 0; i < 10; i++) Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture).velocity.Y -= 2f;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Warn)
			VfxArt.Ring(Main.spriteBatch, new Vector2(Projectile.Center.X, MireMath.Floor(Projectile.Center).Y) - Main.screenPosition,
				new Color(255, 190, 90), 0f, 40f, 0.15f + 0.55f * Age / Warn);
		Draw(Projectile.Center, 0f, Age < Warn ? 0.35f : 1f);
		return false;
	}
}

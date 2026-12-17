using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Mire;

// Chalice arm: a drop marks the ground, then falls onto it and leaves a sticky puddle. ai0, ai1: the mark.
public class MireDrop : BossTrick
{
	private static readonly Color Water = new(90, 140, 255);
	protected override int Warn => 45;
	protected override int Life => 120;
	protected override int FramesFrom => ProjectileID.QueenSlimeGelAttack;
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.QueenSlimeGelAttack;
	protected override Color Tint => Water;

	protected override void Move() {
		Vector2 mark = new(Projectile.ai[0], Projectile.ai[1]);
		if (Age < Warn) {
			VfxArt.SpawnDust(mark + Main.rand.NextVector2Circular(50f, 6f), Vector2.Zero, DustID.WaterCandle, Water, 1f);
			return;
		}
		Projectile.velocity.Y = 14f;
		if (Projectile.Center.Y < mark.Y) return;
		if (Main.netMode != NetmodeID.MultiplayerClient)
			Projectile.NewProjectile(Projectile.GetSource_FromAI(), mark - new Vector2(0f, 8f), Vector2.Zero, ModContent.ProjectileType<MirePuddle>(),
				Projectile.damage, 0f, Main.myPlayer);
		Projectile.Kill();
	}
}

public class MirePuddle : BossTrick
{
	private static readonly Color Water = new(90, 140, 255);
	protected override int Warn => 20;
	protected override int Life => 240;
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (120, 24);
	}

	protected override void Move() {
		if (Age != 40 || Main.netMode == NetmodeID.MultiplayerClient) return;
		for (int i = 0; i < 5; i++)
			Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, new Vector2((i - 2) * 2.6f, -8f), ModContent.ProjectileType<MireBlob>(),
				Projectile.damage, 0f, Main.myPlayer);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Slow, 90);

	public override bool PreDraw(ref Color lightColor) {
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Water, 56f, Age < Warn ? 0.4f : 0.8f);
		return false;
	}
}

public class MireBlob : BossTrick
{
	protected override int Warn => 4;
	protected override int Life => 100;
	protected override int FramesFrom => ProjectileID.QueenSlimeGelAttack;
	protected override Color Tint => new(90, 140, 255);
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.QueenSlimeGelAttack;

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();

	protected override void Move() {
		Projectile.velocity.Y += 0.3f;
		Projectile.rotation += 0.1f;
	}
}

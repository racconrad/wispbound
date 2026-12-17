using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.Boss.Mire;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A shelf that falls from above onto the spot it shadows (the spot is straight below it).
public class FallingShelf : BossTrick
{
	protected override int Warn => 60;
	protected override int Life => 140;
	public override string Texture => "Terraria/Images/Item_" + ItemID.Bookcase;

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (40, 40);
	}

	protected override void Move() {
		if (Age < Warn) return;
		Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 1.2f, 22f);
		if (Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height)) Projectile.Kill();
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Warn)
			VfxArt.Ring(Main.spriteBatch, new Vector2(Projectile.Center.X, MireMath.Floor(Projectile.Center + new Vector2(0f, 560f)).Y) - Main.screenPosition,
				new Color(255, 190, 90), 0f, 26f * Age / Warn, 0.6f);
		return base.PreDraw(ref lightColor);
	}
}

// A circle on the floor that fills for 1.2 s, then bursts and silences whoever stands in it.
public class SilenceSeal : BossTrick
{
	private const float Reach = 90f;
	private static readonly Color Violet = new(190, 120, 255);
	protected override int Warn => 72;
	protected override int Life => 90;
	public override string Texture => "Terraria/Images/Projectile_0";

	protected override void Move() { }

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => MireMath.Reaches(targetHitbox, Projectile.Center, Reach);

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Silenced, 180);

	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		VfxArt.Ring(Main.spriteBatch, at, Violet, 0f, Reach, 0.7f);
		VfxTextures.Bloom(Main.spriteBatch, at, Violet, Age < Warn ? Reach * Age / Warn : Reach * 1.2f, Age < Warn ? 0.4f : 0.9f);
		return false;
	}
}

// Books circle the Librarian (ai0: who) and fly at the player one at a time. ai1: the book's number.
public class OrbitBook : BossTrick
{
	protected override int Warn => 45;
	protected override int Life => 420;
	public override string Texture => "Terraria/Images/Item_" + ItemID.Book;

	protected override void Move() {
		NPC owner = Main.npc[(int)Projectile.ai[0]];
		int number = (int)Projectile.ai[1], total = (int)System.Math.Round((Projectile.ai[1] - number) * 100f);
		if (!owner.active) {
			Projectile.Kill();
			return;
		}
		int launch = 80 + number * 30;
		if (Age < launch) {
			float angle = Age * 0.06f + number * MathHelper.TwoPi / System.Math.Max(1, total);
			Projectile.Center = owner.Center + angle.ToRotationVector2() * 120f;
			Projectile.rotation = angle;
			return;
		}
		if (Age == launch) {
			Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
			Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 12f;
		}
		Projectile.rotation += 0.3f;
	}
}

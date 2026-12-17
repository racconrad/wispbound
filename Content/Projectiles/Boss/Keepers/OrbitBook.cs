using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// Books circle the Librarian (ai0: who) and fly at the player's position one at a time. ai1: the book's number plus
// the total as hundredths. In the last phase a launched book bends toward the player for a moment.
public class OrbitBook : BossTrick
{
	public const int Windup = 80, Spacing = 26;
	private const int Homing = 40;
	protected override int Life => 480;
	private int Number => (int)Projectile.ai[1];
	private int Launch => Windup + Number * Spacing;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Main.projFrames[Type] = 4;
	}

	public override void SetDefaults() {
		base.SetDefaults();
		(Projectile.width, Projectile.height) = (34, 34);
		Projectile.tileCollide = true;
	}

	// Orbiting books are the warning and hurt nothing.
	public override bool? CanDamage() => Age < Launch ? false : null;

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => Projectile.Kill();

	protected override void Move() {
		NPC owner = Main.npc[(int)Projectile.ai[0]];
		if (!owner.active) {
			Projectile.Kill();
			return;
		}
		if (Age < Launch) {
			int total = (int)System.Math.Round((Projectile.ai[1] - Number) * 100f);
			float angle = Age * 0.06f + Number * MathHelper.TwoPi / System.Math.Max(1, total);
			Projectile.Center = owner.Center + angle.ToRotationVector2() * 120f;
			return;
		}
		Projectile.rotation = Projectile.velocity.X * 0.04f;
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
		Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 12f;
		if (Age == Launch) Projectile.velocity = aim;
		else if (owner.ai[3] >= 2f && Age < Launch + Homing) Projectile.velocity = Vector2.Lerp(Projectile.velocity, aim, 0.06f);
		else return;
		if (Age == Launch || Age % 4 == 0) Projectile.netUpdate = true;
	}

	public override bool PreDraw(ref Color lightColor) {
		Draw(Projectile.Center, Projectile.rotation, Age < Launch ? 0.75f : 1f);
		return false;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Weapons.Forest;

namespace Wispbound.Content.Projectiles.Forest;

public partial class WaywardWisp : ModProjectile, IMarkSource
{
	private const int MaxPoints = 40;
	private const float RecordSpeed = 13f;
	private const float ReplaySpeed = 25f;
	private readonly Vector2[] path = new Vector2[MaxPoints];
	private int count;
	private bool IsReplaying => Projectile.ai[0] == 1;
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.netImportant = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.timeLeft = 360;
	}

	public override bool? CanDamage() => IsReplaying && count > 0 ? null : false;
	public override bool? CanCutTiles() => false;
	public override bool ShouldUpdatePosition() => !IsReplaying;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			Projectile.Kill();
			return;
		}
		if (IsReplaying) {
			if (count != 0) Replay();
		}
		else {
			Projectile.timeLeft = 360;
			if (Projectile.owner == Main.myPlayer) Trace(owner);
		}
		if (!Main.dedServ) DrawTrail();
	}

	private void Trace(Player owner) {
		if (count == 0) Record(Projectile.Center);
		Vector2 aim = owner.Center + WithMaxLength(Main.MouseWorld - owner.Center, 520f);
		if (!owner.channel || owner.noItems || owner.CCed || owner.HeldItem.type != ModContent.ItemType<WaywardLantern>()) {
			if (Projectile.localAI[0] <= 4) {
				count = 1;
				Record(aim);
			}
			else RecordAim(aim);
			if (count == 1) Record(path[0] + new Vector2(owner.direction * 18f, 0));
			Projectile.ai[0] = 1;
			Projectile.ai[1] = 1;
			Projectile.Center = path[0];
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = true;
			return;
		}
		if (Projectile.localAI[0]++ % 4 == 0) RecordAim(aim);
		Projectile.velocity = WithMaxLength(path[count - 1] - Projectile.Center, RecordSpeed);
		if (Projectile.localAI[0] % 8 == 0) Projectile.netUpdate = true;
	}

	private void RecordAim(Vector2 aim) => Record(path[count - 1] + WithMaxLength(aim - path[count - 1], RecordSpeed * 4f));

	private static Vector2 WithMaxLength(Vector2 vector, float max) => vector.LengthSquared() > max * max
		? vector.SafeNormalize(Vector2.Zero) * max : vector;

	private void Record(Vector2 point) {
		if (count > 0 && point.DistanceSQ(path[count - 1]) < 4f) return;
		if (count == MaxPoints) System.Array.Copy(path, 1, path, 0, --count);
		path[count++] = point;
	}

	private void Replay() {
		int index = (int)Projectile.ai[1];
		if (index >= count) {
			Projectile.Kill();
			return;
		}
		var difference = path[index] - Projectile.Center;
		Projectile.velocity = difference.LengthSquared() <= ReplaySpeed * ReplaySpeed
			? difference : difference.SafeNormalize(Vector2.Zero) * ReplaySpeed;
		Projectile.Center += Projectile.velocity;
		if (Projectile.Center.DistanceSQ(path[index]) < 0.01f) Projectile.ai[1]++;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (projHitbox.Intersects(targetHitbox)) return true;
		float hitPoint = 0;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
			Projectile.Center - Projectile.velocity, Projectile.Center, Projectile.width, ref hitPoint);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Forest;

public partial class StrayingSwing : ModProjectile, IMarkSource
{
	private const float Reach = 48f;
	private const float EchoAgeOffset = 1000f;
	private float Duration => System.Math.Abs(Projectile.ai[1]);
	private bool IsEcho => Projectile.ai[2] >= EchoAgeOffset;
	private float Age => IsEcho ? Projectile.ai[2] - EchoAgeOffset : Projectile.ai[2];
	internal bool DrawAfterimage => IsEcho && Age > 0;
	internal int Facing => System.Math.Sign(Projectile.ai[1]);
	public Mark Mark => Mark.Haunt;

	// The blade that swings is the one in the inventory.
	public override string Texture => "Wispbound/Content/Items/Weapons/Forest/StrayingSickle";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			Projectile.Kill();
			return;
		}
		float age = Age;
		if (age < 0) {
			if (++Projectile.ai[2] < 0) return;
			Projectile.ai[2] = EchoAgeOffset;
			age = 0;
			if (Main.myPlayer == Projectile.owner) Projectile.netUpdate = true;
		}
		if (age >= Duration) {
			Projectile.Kill();
			return;
		}
		Projectile.ai[2]++;
		float progress = MathHelper.Clamp(age / (Duration - 1), 0, 1);
		Projectile.rotation = Projectile.ai[0] + MathHelper.SmoothStep(-1.25f, 1.25f, progress) * Facing;
		if (!IsEcho && owner.itemAnimation > 0)
			owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);
		if (Main.dedServ) return;
		Shed();
		if (IsEcho && age == 0) SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.45f }, Projectile.Center);
		Lighting.AddLight(Projectile.Center + Projectile.rotation.ToRotationVector2() * 28f, 0.12f, 0.26f, 0.24f);
	}

	public override bool? CanDamage() => Age > 0 ? null : false;
	public override bool? CanCutTiles() => false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		float hitPoint = 0;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
			Projectile.Center + Projectile.rotation.ToRotationVector2() * Reach, 12f, ref hitPoint);
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age <= 0) return false;
		Texture2D blade = TextureAssets.Projectile[Type].Value;
		Color color = IsEcho ? new Color(130, 238, 215) * 0.6f : lightColor;
		DrawSmear();
		Vector2 center = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Reach * 0.47f);
		Main.EntitySpriteDraw(blade, center - Main.screenPosition, null, color, Projectile.rotation + MathHelper.PiOver4,
			blade.Size() * 0.5f, 1f, SpriteEffects.None);
		return false;
	}
}

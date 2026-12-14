using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// Raises a dust devil on whatever it strikes.
public class DevilLashWhip : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

	public override void SetDefaults() {
		Projectile.DefaultToWhip();
		Projectile.WhipSettings.Segments = 18;
		Projectile.WhipSettings.RangeMultiplier = 1.05f;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		target.AddBuff(BuffID.ThornWhipNPCDebuff, 240);
		Player owner = Main.player[Projectile.owner];
		owner.MinionAttackTargetNPC = target.whoAmI;
		int devil = ModContent.ProjectileType<LashDevil>();
		if (owner.ownedProjectileCounts[devil] == 0)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, devil,
				System.Math.Max(1, damageDone / 2), 0f, Projectile.owner);
		Projectile.damage = System.Math.Max(1, (int)(Projectile.damage * 0.7f));
	}

	public override bool PreDraw(ref Color lightColor) {
		BogLashWhip.DrawSegments(Projectile);
		return false;
	}
}

public class LashDevil : GuardianShot
{
	public override void SetDefaults() {
		Friendly(44, DamageClass.Summon, 90, -1);
		Projectile.height = 70;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		if (Closest(160f) is { } prey)
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, System.Math.Sign(prey.Center.X - Projectile.Center.X) * 1.6f, 0.05f);
		Lighting.AddLight(Projectile.Center, GuardianElement.Desert.Mid.ToVector3() * 0.5f);
	}

	public override bool PreDraw(ref Color lightColor) {
		GuardianAttack.Swirl(Main.spriteBatch, Projectile.Bottom - Main.screenPosition, GuardianElement.Desert.Mid,
			Projectile.timeLeft * 0.2f);
		return false;
	}
}

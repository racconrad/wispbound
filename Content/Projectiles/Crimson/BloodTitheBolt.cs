using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Weapons.Crimson;

namespace Wispbound.Content.Projectiles.Crimson;

public class BloodTitheBolt : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 110;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 16;
	}

	public override void AI() {
		Projectile.velocity.Y += 0.12f;
		Projectile.rotation = Projectile.velocity.ToRotation();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Player owner = Main.player[Projectile.owner];
		UpirDebtPlayer debt = owner.GetModPlayer<UpirDebtPlayer>();
		debt.StealLife(3);
		if (debt.BloodDebt > 0 && Main.myPlayer == owner.whoAmI) {
			owner.statMana = System.Math.Min(owner.statManaMax2, owner.statMana + 4);
			owner.ManaEffect(4);
		}
	}
}

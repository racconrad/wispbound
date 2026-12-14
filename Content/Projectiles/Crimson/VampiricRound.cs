using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Weapons.Crimson;

namespace Wispbound.Content.Projectiles.Crimson;

public class VampiricRound : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 160;
		Projectile.extraUpdates = 1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		if (Projectile.localAI[0] == 0f) {
			Projectile.localAI[0] = 1f;
			if (Main.player[Projectile.owner].GetModPlayer<UpirDebtPlayer>().BloodDebt >= 15)
				Projectile.penetrate = 2;
		}
		Projectile.rotation = Projectile.velocity.ToRotation();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		Main.player[Projectile.owner].GetModPlayer<UpirDebtPlayer>().StealLife(2);
}

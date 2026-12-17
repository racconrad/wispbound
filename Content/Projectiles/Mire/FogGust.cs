using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Mire;

// A short breath of spores from the pitcher: it slows, poisons what it touches and thins out.
public class FogGust : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.penetrate = 3;
		Projectile.timeLeft = 45;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		Projectile.velocity *= 0.95f;
		if (Main.dedServ) return;
		Dust spore = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch, 0f, 0f, 0, default, 1.1f);
		spore.noGravity = true;
		spore.velocity = Projectile.velocity * 0.4f + Main.rand.NextVector2Circular(0.6f, 0.6f);
		if (Main.rand.NextBool(2)) {
			Dust smoke = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 160, new Color(170, 225, 185), 1.3f);
			smoke.noGravity = true;
			smoke.velocity *= 0.3f;
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 180);

	public override bool PreDraw(ref Color lightColor) => false;
}

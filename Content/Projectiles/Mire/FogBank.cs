using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mire;

public class FogBank : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = 108;
		Projectile.height = 58;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 720;
		Projectile.alpha = 110;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 35;
	}

	public override bool? CanCutTiles() => false;

	public override bool? CanHitNPC(NPC target) {
		foreach (Projectile other in Main.ActiveProjectiles) {
			if (other.owner == Projectile.owner && other.type == Type && other.identity < Projectile.identity && other.Hitbox.Intersects(target.Hitbox))
				return false;
		}
		return null;
	}

	public override void AI() {
		// Poured from the jug, the bank rolls out and settles where it slows down.
		Projectile.velocity *= 0.93f;
		Projectile.alpha = Projectile.timeLeft < 30 ? 255 - Projectile.timeLeft * 4 : 130;
		if (Main.dedServ) return;
		Lighting.AddLight(Projectile.Center, 0.08f, 0.23f, 0.16f);
		if (Projectile.localAI[0]++ == 0f) Puff(14);
		if (Projectile.timeLeft > 30 && Main.rand.NextBool(2)) Mist();
		if (Main.rand.NextBool(8))
			Dust.NewDustPerfect(Projectile.position + new Vector2(Main.rand.NextFloat(Projectile.width), Main.rand.NextFloat(Projectile.height)),
				DustID.GreenTorch, new Vector2(0f, -Main.rand.NextFloat(0.3f, 0.9f)), 0, default, 1f).noGravity = true;
	}

	// Pale green vapour drifting up inside the bank.
	private void Mist() {
		Dust smoke = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 150, new Color(170, 225, 185), 1.6f);
		smoke.noGravity = true;
		smoke.velocity = new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(0.1f, 0.5f));
	}

	private void Puff(int count) {
		for (int i = 0; i < count; i++) Mist();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.dedServ) return;
		for (int i = 0; i < 6; i++)
			Dust.NewDustPerfect(target.Center, DustID.GreenTorch, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f).noGravity = true;
	}
}

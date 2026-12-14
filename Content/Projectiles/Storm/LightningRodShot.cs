using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Storm;

public class LightningRodShot : ModProjectile, IMarkSource
{
	private const int StuckTicks = 900;
	private ref float Stuck => ref Projectile.ai[0];
	private ref float Host => ref Projectile.ai[1];
	private ref float HostId => ref Projectile.ai[2];
	public Mark Mark => Mark.Static;

	public bool IsStuck => Stuck == 1f;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 90;
		Projectile.ignoreWater = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool? CanDamage() => IsStuck ? false : null;

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (IsStuck || Main.myPlayer != Projectile.owner)
			return;

		Stuck = 1f;
		Host = target.whoAmI;
		HostId = target.netID;
		Projectile.timeLeft = StuckTicks;
		Projectile.velocity = Vector2.Zero;
		Projectile.netUpdate = true;
		Main.player[Projectile.owner].GetModPlayer<LightningRodPlayer>().Anchor(Projectile, target);
	}

	public override void AI() {
		if (!IsStuck) {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			return;
		}

		int index = (int)Host;
		if (index < 0 || index >= Main.maxNPCs) {
			Projectile.Kill();
			return;
		}
		NPC host = Main.npc[index];
		if (!host.active || host.netID != (int)HostId) {
			Projectile.Kill();
			return;
		}

		Projectile.velocity = Vector2.Zero;
		// The offset is derived locally so every client sticks the rod at the same spot without extra sync.
		if (Projectile.localAI[2] == 0f) {
			Projectile.localAI[0] = Projectile.Center.X - host.Center.X;
			Projectile.localAI[1] = Projectile.Center.Y - host.Center.Y;
			Projectile.localAI[2] = 1f;
		}
		else {
			Projectile.Center = host.Center + new Vector2(Projectile.localAI[0], Projectile.localAI[1]);
		}

		if (!Main.dedServ) {
			Lighting.AddLight(Projectile.Center, 0.2f, 0.45f, 0.55f);
		}
	}

	public override Color? GetAlpha(Color lightColor) => Color.White;
}

using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Underworld;

public class AshMote : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;
	private bool Settled => Projectile.ai[0] > 0f;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool? CanDamage() => Settled ? false : null;

	public override void AI() {
		Projectile.ai[1]++;
		if (Settled) {
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation = 0f;
			Projectile.tileCollide = false;
			if (Projectile.localAI[0] == 0f) {
				Projectile.timeLeft = (int)Projectile.ai[0];
				Projectile.localAI[0] = 1f;
			}
			Projectile.ai[0]--;
			return;
		}
		Projectile.velocity.X *= 0.982f;
		Projectile.velocity.Y = Math.Min(9f, Projectile.velocity.Y + 0.24f);
		Projectile.rotation += Projectile.velocity.X * 0.04f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (oldVelocity.Y > 0f && Projectile.velocity.Y != oldVelocity.Y) {
			Projectile.ai[0] = 480f;
			Projectile.timeLeft = 480;
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = Main.myPlayer == Projectile.owner;
		}
		return false;
	}

	internal static void IgniteTouching(Rectangle area, int owner) {
		int type = ModContent.ProjectileType<AshMote>();
		if (Main.dedServ || Main.myPlayer != owner || Main.player[owner].ownedProjectileCounts[type] == 0) return;
		foreach (Projectile mote in Main.ActiveProjectiles) {
			if (mote.type != type || mote.owner != owner || mote.ai[0] <= 0f || !area.Intersects(mote.Hitbox)) continue;
			Projectile.NewProjectile(mote.GetSource_FromThis(), mote.Center, Vector2.Zero,
				ModContent.ProjectileType<AshEruption>(), mote.damage * 2, mote.knockBack, owner);
			mote.Kill();
		}
	}
}

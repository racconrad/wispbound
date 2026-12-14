using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	public class ThunderforkProj : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear);
			Projectile.width = 54;
			Projectile.height = 54;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 14;
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner];
			if (!player.active || player.dead || player.itemAnimation <= 0) {
				Projectile.Kill();
				return false;
			}
			int duration = Math.Max(1, player.itemAnimationMax);
			Projectile.timeLeft = Math.Min(Projectile.timeLeft, duration);
			Vector2 direction = Projectile.velocity.SafeNormalize(new Vector2(player.direction, 0f));
			Projectile.velocity = direction;
			Projectile.direction = Projectile.spriteDirection = direction.X >= 0f ? 1 : -1;
			player.ChangeDir(Projectile.direction);
			player.heldProj = Projectile.whoAmI;
			float half = duration * 0.5f;
			float progress = 1f - Math.Abs(Projectile.timeLeft - half) / half;
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(direction * 24f, direction * 96f, progress);
			Projectile.rotation = direction.ToRotation() + MathHelper.ToRadians(Projectile.spriteDirection < 0 ? 45f : 135f);
			if (Projectile.ai[0] == 1f && Projectile.ai[1] == 0f && Projectile.timeLeft <= half && Projectile.owner == Main.myPlayer) {
				Projectile.ai[1] = 1f;
				Projectile.netUpdate = true;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * 10f,
					ModContent.ProjectileType<StaticBolt>(), Projectile.damage, 2f, Projectile.owner);
			}
			return false;
		}
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Armor.Wispite;

namespace Wispbound.Content.Projectiles.Wispite
{
	// What a wooden arrow becomes in the Vow Bow: passes through one enemy and leaves a flame behind.
	public class VowArrow : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenArrowFriendly);
			AIType = ProjectileID.WoodenArrowFriendly;
			Projectile.penetrate = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void PostAI() {
			WispFlame.Emit(Projectile.Center, Vector2.Zero, new Color(90, 235, 215), 0.5f, 1, 2f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer || Projectile.localAI[1]++ > 0) return;
			Projectile.NewProjectile(Projectile.GetSource_OnHit(target), target.Center, new Vector2(0f, -5f),
				ModContent.ProjectileType<WispiteFlame>(), System.Math.Max(1, damageDone / 3), 1f, Projectile.owner, target.whoAmI);
		}
	}
}

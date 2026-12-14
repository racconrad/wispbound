using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Wispite
{
	// Leaves a lantern burning where it latches. The chain is a string of prayer beads.
	public class LanternHookHead : ModProjectile
	{
		public override void SetStaticDefaults() => ProjectileID.Sets.SingleGrappleHook[Type] = true;

		public override void SetDefaults() => Projectile.CloneDefaults(ProjectileID.GemHookAmethyst);

		public override float GrappleRange() => 400f;

		public override void NumGrappleHooks(Player player, ref int numHooks) => numHooks = 1;

		public override void GrappleRetreatSpeed(Player player, ref float speed) => speed = 16f;

		public override void GrapplePullSpeed(Player player, ref float speed) => speed = 12f;

		public override void PostAI() {
			Lighting.AddLight(Projectile.Center, 0.4f, 0.9f, 0.8f);
			// ai[0] is 2 while latched.
			if (Projectile.ai[0] != 2f || Projectile.localAI[1] != 0f || Projectile.owner != Main.myPlayer) return;
			Projectile.localAI[1] = 1f;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<LanternGlow>(), 0, 0f, Projectile.owner);
		}

		public override bool PreDrawExtras() {
			Vector2 from = Main.player[Projectile.owner].MountedCenter - Main.screenPosition;
			Vector2 along = Projectile.Center - Main.screenPosition - from;
			int beads = Math.Max(1, (int)(along.Length() / 10f));
			for (int i = 1; i < beads; i++) {
				Vector2 at = from + along * (i / (float)beads);
				VfxArt.Line(Main.spriteBatch, at - new Vector2(3f, 0f), at + new Vector2(3f, 0f),
					i % 4 == 0 ? new Color(90, 235, 215) : new Color(150, 105, 60), 6f, 1f);
			}
			return false;
		}
	}
}

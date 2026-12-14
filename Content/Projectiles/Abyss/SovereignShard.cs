using Microsoft.Xna.Framework;
using Terraria;
using Microsoft.Xna.Framework.Graphics;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss
{
	// A granite crystal thrown by the sword. ai[0] bends its path a little each tick (0 flies straight).
	public class SovereignShard : SovereignAttackProjectile
	{
		protected override int Life => 170;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.tileCollide = true;
		}

		protected override void Behave() {
			Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0]);
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (Main.dedServ)
				return;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.4f, 0.5f);
			SovereignFx.Streak(Projectile.Center, Projectile.velocity);
		}

		// The crystal sheet holds three poses twice with different lighting; flipping through them reads as a tumble.
		public override bool PreDraw(ref Color lightColor) {
			int frame = (Age / 3 + Projectile.whoAmI) % VfxSheet.Crystal.Frames;
			float fade = System.Math.Min(1f, Age / 6f);
			VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, SovereignFx.Cyan, 30f, 0.7f * fade);
			VfxSheet.Crystal.Draw(Main.spriteBatch, frame, Projectile.Center, Color.White * fade);
			return false;
		}

		public override void OnKill(int timeLeft) {
			if (Main.dedServ)
				return;
			for (int i = 0; i < 4; i++)
				new SheetParticle(VfxSheet.Crystal, i % 3 + 1, 1, Projectile.Center, Main.rand.NextVector2Circular(4f, 4f), Main.rand.NextFloat(6.28f), 22, Color.White, 0.94f, 0.1f).Emit();
			for (int i = 0; i < 4; i++)
				new ShardParticle(Projectile.Center, Main.rand.NextVector2Circular(4f, 4f), SovereignFx.Cyan, 0.9f, 20).Emit();
		}
	}
}

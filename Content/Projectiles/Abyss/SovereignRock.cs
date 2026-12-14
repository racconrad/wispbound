using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Projectiles.Abyss
{
	// Rubble shaken from the wall. ai[0] is how long it hangs cracking before it falls.
	public class SovereignRock : SovereignAttackProjectile
	{
		protected override int Life => 330;
		private int Delay => (int)Projectile.ai[0];

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 40;
			Projectile.height = 40;
		}

		protected override void Behave() {
			bool falling = Age >= Delay;
			Projectile.tileCollide = falling;
			Projectile.hostile = falling;
			if (!falling) {
				Projectile.velocity = Vector2.Zero;
				if (!Main.dedServ && Age % 4 == 0)
					Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 6f), DustID.Stone,
						new Vector2(0f, Main.rand.NextFloat(0.5f, 2f)), 0, default, 1.1f);
				return;
			}
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.4f, 16f);
			Projectile.rotation += 0.12f;
			if (!Main.dedServ && Age % 3 == 0)
				Dust.NewDustPerfect(Projectile.Center, DustID.Stone, Vector2.Zero, 0, default, 1.2f).noGravity = true;
		}

		// Whole while it falls; the hang shows the cracked frame for its last third so the drop can be read.
		public override bool PreDraw(ref Color lightColor) {
			bool hanging = Age < Delay;
			Vector2 at = Projectile.Center + (hanging ? new Vector2(System.MathF.Sin(Age * 1.9f) * 2f, 0f) : Vector2.Zero);
			int frame = hanging && Age > Delay * 0.66f ? 1 : 0;
			VfxSheet.Rock.Draw(Main.spriteBatch, frame, at, Color.White, hanging ? 0f : Projectile.rotation);
			return false;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => true;

		public override void OnKill(int timeLeft) {
			if (Main.dedServ)
				return;
			VfxShake.Cue(Projectile.Center);
			for (int i = 0; i < 10; i++)
				Dust.NewDustPerfect(Projectile.Center, DustID.Stone, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.3f);
			// The last two frames of the sheet are the break and the settling dust.
			for (int i = 0; i < 6; i++)
				new SheetParticle(VfxSheet.Debris, Main.rand.Next(VfxSheet.Debris.Frames), 1, Projectile.Center, Main.rand.NextVector2Circular(5f, 5f) + new Vector2(0f, -2f),
					Main.rand.NextFloat(6.28f), 36, new Color(120, 128, 168), 0.96f, 0.3f).Emit();
			new SheetParticle(VfxSheet.Rock, 2, 2, Projectile.Center, Vector2.Zero, 0f, 26, Color.White).Emit();
		}
	}
}

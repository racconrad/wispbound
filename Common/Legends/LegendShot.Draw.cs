using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Legends;

public partial class LegendShot
{
	private VfxTrail trail;

	public override void PostAI(Projectile projectile) {
		if (Weapon == 0 || Main.dedServ) return;
		trail.Record(projectile.Center);
		Color light = LegendRules.Light(Weapon) ?? Color.White;
		Lighting.AddLight(projectile.Center, light.ToVector3() * 0.5f);
		// Magic sheds sparks on top of its tail; hot rounds burn.
		if ((Weapon is ItemID.WaterBolt or ItemID.DemonScythe || hot) && Main.rand.NextBool(3))
			new SparkParticle(projectile.Center + Main.rand.NextVector2Circular(6f, 6f), -projectile.velocity * 0.1f, light, 0.9f, 18, 0.92f).Emit();
	}

	// Whatever spins or is large leaves ghosts of its own sprite; small fast shots leave a tail.
	private bool Ghosts(Projectile projectile) =>
		Weapon is ItemID.DemonScythe or ItemID.EnchantedSword || System.Math.Max(projectile.width, projectile.height) >= 26;

	public override bool PreDraw(Projectile projectile, ref Color lightColor) {
		if (Weapon == 0) return true;
		Color light = hot ? new Color(255, 120, 40) : LegendRules.Light(Weapon) ?? Color.White;
		VfxTextures.Bloom(Main.spriteBatch, projectile.Center - Main.screenPosition, light,
			System.Math.Max(projectile.width, projectile.height) + 14f, 0.45f);
		if (Ghosts(projectile)) SpriteGhosts.Draw(projectile, trail, light);
		else if (projectile.velocity.LengthSquared() > 6f)
			VfxTrails.QueueProjectile(projectile.Center, trail, Color.Lerp(Color.White, light, 0.55f), light,
				hot ? 9f : 6f, projectile.Opacity * 0.8f, VfxTrails.TrailShape.Taper);
		return true;
	}
}

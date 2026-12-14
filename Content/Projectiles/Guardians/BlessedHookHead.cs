using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Guardians;

// A hook whose chain is a strand of light.
public class BlessedHookHead : ModProjectile
{
	public override void SetStaticDefaults() => ProjectileID.Sets.SingleGrappleHook[Type] = true;

	public override void SetDefaults() => Projectile.CloneDefaults(ProjectileID.GemHookAmethyst);

	public override float GrappleRange() => 480f;

	public override void NumGrappleHooks(Player player, ref int numHooks) => numHooks = 1;

	public override void GrappleRetreatSpeed(Player player, ref float speed) => speed = 20f;

	public override void GrapplePullSpeed(Player player, ref float speed) => speed = 14f;

	public override void PostAI() => Lighting.AddLight(Projectile.Center, 0.9f, 0.75f, 0.4f);

	public override bool PreDrawExtras() {
		Vector2 from = Main.player[Projectile.owner].MountedCenter - Main.screenPosition;
		Vector2 to = Projectile.Center - Main.screenPosition;
		Vector2 along = to - from, side = along.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
		int links = Math.Max(1, (int)(along.Length() / 20f));
		float time = (float)Main.GameUpdateCount * 0.25f;
		Vector2 previous = from;
		for (int i = 1; i <= links; i++) {
			Vector2 next = from + along * (i / (float)links) + side * (MathF.Sin(i * 0.9f - time) * 3f * (i < links ? 1f : 0f));
			VfxArt.Line(Main.spriteBatch, previous, next, new Color(255, 190, 70), 7f, 0.35f);
			VfxArt.Line(Main.spriteBatch, previous, next, new Color(255, 250, 220), 2f, 0.95f);
			previous = next;
		}
		VfxTextures.Bloom(Main.spriteBatch, to, new Color(255, 214, 110), 18f, 0.8f);
		return false;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Moon;

// One light orbiting the player per crescendo step. ai[0]: player, ai[1]: steps.
public class CrescendoMotes : ModProjectile
{
	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 2;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = Crescendo.Window;
	}

	public static void Show(Player player, int steps) {
		int type = ModContent.ProjectileType<CrescendoMotes>();
		foreach (Projectile other in Main.ActiveProjectiles)
			if (other.type == type && (int)other.ai[0] == player.whoAmI) other.Kill();
		if (steps > 0)
			Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero, type, 0, 0f, Main.myPlayer, player.whoAmI, steps);
	}

	public override void AI() {
		Player player = Main.player[(int)Projectile.ai[0]];
		if (!player.active || player.dead) {
			Projectile.Kill();
			return;
		}
		Projectile.Center = player.Center;
	}

	public override bool PreDraw(ref Color lightColor) {
		Player player = Main.player[(int)Projectile.ai[0]];
		float fade = MathHelper.Clamp(Projectile.timeLeft / 90f, 0f, 1f);
		for (int i = 0; i < (int)Projectile.ai[1]; i++) {
			float angle = Main.GlobalTimeWrappedHourly * 3f + i * MathHelper.TwoPi / Crescendo.Steps;
			Vector2 at = player.MountedCenter + angle.ToRotationVector2() * new Vector2(34f, 22f) - Main.screenPosition;
			Color tint = Color.Lerp(new Color(190, 210, 255), new Color(180, 95, 255), i / (float)(Crescendo.Steps - 1));
			VfxTextures.Bloom(Main.spriteBatch, at, tint, 13f, 0.9f * fade);
			VfxTextures.Bloom(Main.spriteBatch, at, Color.White, 5f, fade);
		}
		return false;
	}
}

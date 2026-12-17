using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

// The robe's purple glow on every player, and a rainbow "Wizard Did It" on every tenth cast.
public class WizardAura : ModPlayer
{
	private const int Every = 10;

	private int casts;

	public override void PostUpdate() {
		if (!WizardWorld.On || Main.dedServ || Player.dead) return;
		Lighting.AddLight(Player.Center, 0.35f, 0.2f, 0.6f);
		if (Main.GameUpdateCount % 10 != 0) return;
		Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(18f, 26f), DustID.PurpleTorch, new Vector2(0f, -0.8f), 0, default, 1.2f).noGravity = true;
	}

	public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (WizardWorld.On && Player.whoAmI == Main.myPlayer && ++casts % Every == 0) DidIt();
		return true;
	}

	private void DidIt() {
		if (Main.dedServ) return;
		for (int i = 0; i < 30; i++) {
			Color color = Main.hslToRgb(i / 30f, 1f, 0.6f);
			Dust.NewDustPerfect(Player.Center, DustID.RainbowMk2, Vector2.UnitX.RotatedBy(i / 30f * MathHelper.TwoPi) * 5f, 0, color, 1.5f).noGravity = true;
		}
		SoundEngine.PlaySound(SoundID.Item29, Player.Center);
		CombatText.NewText(Player.Hitbox, Color.White, WizardPlayer.Line("DidIt"));
	}
}

// Everything friendly leaves sparkles, crooked or not.
public class WizardTrail : GlobalProjectile
{
	public override void PostAI(Projectile projectile) {
		if (!WizardWorld.On || Main.dedServ || !projectile.friendly || projectile.minion || projectile.sentry
			|| projectile.velocity.LengthSquared() < 1f || !Main.rand.NextBool(2)) return;
		Dust.NewDustPerfect(projectile.Center, Main.rand.NextBool() ? DustID.Enchanted_Gold : DustID.Enchanted_Pink,
			projectile.velocity * -0.1f, 0, default, 1.1f).noGravity = true;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Buffs.Fae;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

// A thrown shard of bad luck.
public class MisfortuneHex : ModProjectile
{
	public override string Texture => "Wispbound/Common/Vfx/Sheets/FxGuardianCrystalPieces";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.timeLeft = 150;
	}

	public override void AI() {
		Projectile.rotation += 0.22f;
		Lighting.AddLight(Projectile.Center, 0.35f, 0.2f, 0.5f);
		if (!Main.dedServ && Projectile.timeLeft % 4 == 0)
			new RoundGlowParticle(Projectile.Center, -Projectile.velocity * 0.1f, new Color(165, 110, 215), 0.6f, 18).Emit();
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(ModContent.BuffType<MisfortuneDebuff>(), 180);

	public override bool PreDraw(ref Color lightColor) {
		VfxSheet.GuardianCrystalPieces.Draw(Main.spriteBatch, 0, Projectile.Center, Color.White, Projectile.rotation);
		return false;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Snow;

public class FrostBreath : ModProjectile
{
	public override string Texture => "Wispbound/Content/Projectiles/Snow/YukiPuff";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.hostile = true;
		Projectile.coldDamage = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 36;
	}

	public override void AI() {
		Projectile.rotation += 0.1f;
		if (!Main.dedServ && Main.rand.NextBool(3))
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Vector2.Zero, DustID.TintableDustLighted,
				VfxPalette.For(this), 1f);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Chilled, 180);
}

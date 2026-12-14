using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Corruption;

public class MisfortuneRicochet : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Generic;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 40;
		Projectile.tileCollide = false;
	}

	public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? false : null;

	public override void AI() {
		Projectile.rotation += 0.35f;
		if (!Main.dedServ && Main.rand.NextBool(2))
			VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
	}
}

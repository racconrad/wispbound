using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Corruption;

public class LikhoGlanceBolt : ModProjectile
{
	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.timeLeft = 140;
		Projectile.tileCollide = false;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		if (!Main.dedServ && Main.rand.NextBool(2))
			VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.2f, DustID.TintableDustLighted, new Color(192, 112, 240), 1f);
		// Splits once perpendicular when passing near a player (if primary bolt, ai[0] == 0).
		if (Projectile.ai[0] != 0f || Main.netMode == NetmodeID.MultiplayerClient)
			return;
		Player nearest = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
		if (nearest.active && !nearest.dead && Projectile.DistanceSQ(nearest.Center) < 96f * 96f) {
			Projectile.ai[0] = 1f;
			Vector2 perp = Projectile.velocity.RotatedBy(MathHelper.PiOver2) * 0.7f;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, perp, Type, Projectile.damage, 1f, Main.myPlayer, 1f);
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, -perp, Type, Projectile.damage, 1f, Main.myPlayer, 1f);
			Projectile.netUpdate = true;
		}
	}
}

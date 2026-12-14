using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Hollow;

public class NeedleWeakPoint : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
		Projectile.ignoreWater = true;
	}

	public static Projectile Find(NPC target, int owner) {
		int type = ModContent.ProjectileType<NeedleWeakPoint>();
		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.type == type && shot.owner == owner && shot.ai[0] == target.whoAmI && shot.ai[1] == target.netID)
				return shot;
		}
		return null;
	}

	public override bool? CanCutTiles() => false;

	public override void AI() {
		int index = (int)Projectile.ai[0];
		if (index < 0 || index >= Main.maxNPCs) {
			Projectile.Kill();
			return;
		}
		NPC target = Main.npc[index];
		if (!target.active || target.netID != (int)Projectile.ai[1]) {
			Projectile.Kill();
			return;
		}

		Projectile.Center = target.Center + Projectile.ai[2].ToRotationVector2() * new Vector2(target.width, target.height) * 0.45f;
		if (!Main.dedServ)
			Lighting.AddLight(Projectile.Center, 0.2f, 0.12f, 0.5f);
	}

	public override bool PreDraw(ref Color lightColor) => Projectile.timeLeft > 30 || Projectile.timeLeft % 6 < 3;
	public override Color? GetAlpha(Color lightColor) => Color.White;

	public override void OnKill(int timeLeft) {
		if (Main.dedServ)
			return;
		for (int i = 0; i < 8; i++)
			VfxArt.SpawnDust(Projectile.Center, Main.rand.NextVector2Circular(3f, 3f), Terraria.ID.DustID.TintableDustLighted, VfxPalette.For(this), 1f, ambient: false);
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Dungeon;

/// <summary>A slow soul that breaks into three near its prey. ai[0] target player, ai[1] 1 once split.</summary>
public class SplittingSoul : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_0";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 110;
	}

	private static readonly Color Spirit = new(110, 210, 255);

	public override bool PreDraw(ref Color lightColor) {
		bool whole = Projectile.ai[1] == 0f;
		DangerGlow.Halo(Projectile.Center, Spirit, whole ? 70f : 44f);
		Vector2 at = Projectile.Center - Main.screenPosition;
		VfxArt.Line(Main.spriteBatch, at, at - Projectile.velocity * 7f, Spirit, whole ? 14f : 9f, 0.7f);
		return false;
	}

	public override void AI() {
		if (Projectile.localAI[0]++ == 0f && Projectile.ai[1] == 0f)
			PartVfx.Cast(Projectile.Center, Projectile.velocity, VfxStyle.Void, Spirit, 1.3f);
		if (!Main.dedServ)
			VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), Projectile.velocity * 0.2f,
				DustID.SpectreStaff, default, Projectile.ai[1] == 0f ? 1.8f : 1.2f, ambient: false);
		if (Projectile.ai[1] != 0f || Projectile.owner != Main.myPlayer)
			return;
		Player target = Main.player[(int)Projectile.ai[0]];
		if (Projectile.timeLeft > 20 && Vector2.Distance(Projectile.Center, target.Center) > 170f)
			return;
		Vector2 aim = Projectile.DirectionTo(target.Center) * 7f;
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, aim.RotatedBy(i * 0.45f),
				Type, Projectile.damage, 2f, Main.myPlayer, Projectile.ai[0], 1f);
		Projectile.Kill();
	}
}

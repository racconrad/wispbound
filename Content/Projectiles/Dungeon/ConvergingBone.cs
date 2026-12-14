using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Dungeon;

/// <summary>A bone that hangs around a point before rushing into it. ai[0] counts the wait down.</summary>
public class ConvergingBone : ModProjectile
{
	private const int Wait = 45;
	private const float Radius = 140f;
	private const float Speed = 6f;
	private static readonly Color Violet = new(180, 110, 255);

	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SkeletonBone;

	internal static void Spawn(NPC caster, Vector2 center, float angle, int damage) {
		Vector2 away = angle.ToRotationVector2();
		Projectile.NewProjectile(caster.GetSource_FromAI(), center + away * Radius, -away * Speed,
			ModContent.ProjectileType<ConvergingBone>(), damage, 2f, Main.myPlayer, Wait);
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Wait + 60;
	}

	public override bool ShouldUpdatePosition() => Projectile.ai[0] <= 0f;

	public override bool CanHitPlayer(Player target) => Projectile.ai[0] <= 0f;

	public override bool PreDraw(ref Color lightColor) {
		DangerGlow.Halo(Projectile.Center, Violet, 46f);
		if (Projectile.ai[0] > 0f) {
			// The line it will rush along.
			Vector2 from = Projectile.Center - Main.screenPosition;
			VfxArt.Line(Main.spriteBatch, from, from + Projectile.velocity.SafeNormalize(Vector2.Zero) * Radius,
				Violet, 6f, 0.7f * (1f - Projectile.ai[0] / Wait) + 0.25f);
		}
		lightColor = Color.White;
		return true;
	}

	public override void AI() {
		if (Projectile.localAI[0]++ == 0f)
			PartVfx.Cast(Projectile.Center, Projectile.velocity, VfxStyle.Void, Violet);
		Projectile.rotation += 0.3f;
		if (Projectile.ai[0] <= 0f)
			return;
		Projectile.ai[0]--;
		if (!Main.dedServ)
			VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), Vector2.Zero, DustID.Bone, default, 0.9f, ambient: false);
	}
}

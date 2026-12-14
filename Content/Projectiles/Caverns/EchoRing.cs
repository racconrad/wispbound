using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Caverns;
using Wispbound.Content.NPCs.Caverns;

namespace Wispbound.Content.Projectiles.Caverns;

public class EchoRing : ModProjectile, IMarkSource
{
	private const int Duration = 24;
	private const float Step = 20f;
	public Mark Mark => Mark.Shard;
	private float Radius => MathHelper.Clamp(Projectile.ai[0] * Step, 0, Duration * Step);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 4;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.timeLeft = Duration + 1;
	}

	public override bool ShouldUpdatePosition() => false;
	public override bool? CanCutTiles() => false;
	public override void AI() => Projectile.ai[0]++;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 center = Projectile.Center;
		Vector2 near = Vector2.Clamp(center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
		float farX = Math.Max(Math.Abs(center.X - targetHitbox.Left), Math.Abs(center.X - targetHitbox.Right));
		float farY = Math.Max(Math.Abs(center.Y - targetHitbox.Top), Math.Abs(center.Y - targetHitbox.Bottom));
		float inner = Math.Max(0, Radius - Step);
		return Vector2.DistanceSquared(center, near) <= Radius * Radius && farX * farX + farY * farY >= inner * inner;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Projectile.owner == Main.myPlayer)
			target.AddBuff(ModContent.BuffType<Echoed>(), CavernStatus.EchoTicks);
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D texture = TextureAssets.Projectile[Type].Value;
		int count = Math.Max(8, (int)(Radius * MathHelper.TwoPi / 22f));
		Color color = Color.White * (1f - Radius / (Duration * Step * 1.25f));
		for (int i = 0; i < count; i++) {
			float angle = i * MathHelper.TwoPi / count;
			Vector2 spot = Projectile.Center + angle.ToRotationVector2() * Radius - Main.screenPosition;
			Main.EntitySpriteDraw(texture, spot, null, color, angle, texture.Size() / 2f, 1f, SpriteEffects.None);
		}
		return false;
	}
}

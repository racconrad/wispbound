using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Desert;

public partial class ScarabMinion : ModProjectile, IMarkSource
{
	private const int Roll = 0;
	private const int Ram = 1;
	private const int Return = 2;
	private const float MaxBallTicks = 240f;

	private static Asset<Texture2D> sandBallTexture;

	// ai[0] state, ai[1] ticks spent rolling on ground (0..240 -> 1x..3x ball), ai[2] ram ticks left.
	private ref float State => ref Projectile.ai[0];
	private ref float BallTicks => ref Projectile.ai[1];
	private ref float RamTicks => ref Projectile.ai[2];
	private ref float Cooldown => ref Projectile.localAI[0];
	private ref float BallRotation => ref Projectile.localAI[1];

	public Mark Mark => Mark.Static;
	private float BallScale => 1f + 1.5f * MathHelper.Clamp(BallTicks / MaxBallTicks, 0f, 1f);

	private Vector2 BallCenter {
		get {
			int facing = Projectile.spriteDirection == 0 ? 1 : Projectile.spriteDirection;
			float scale = BallScale;
			return Projectile.Center + new Vector2(facing * (10f + 7f * scale), 4f - 5f * (scale - 1f));
		}
	}

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 3;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 24;
		Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.netImportant = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 16;
	}

	public override bool? CanCutTiles() => false;
	public override bool? CanDamage() => State == Ram ? null : false;
	public override bool MinionContactDamage() => State == Ram;
	public override bool OnTileCollide(Vector2 oldVelocity) => false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (projHitbox.Intersects(targetHitbox))
			return true;
		int radius = (int)(9f * BallScale);
		Vector2 center = BallCenter;
		Rectangle ballBox = new((int)center.X - radius, (int)center.Y - radius, radius * 2, radius * 2);
		return ballBox.Intersects(targetHitbox);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		float scale = BallScale;
		modifiers.SourceDamage *= scale;
		modifiers.Knockback *= MathHelper.Lerp(1f, 1.8f, (scale - 1f) * 0.5f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		BurstBall(BallCenter, BallScale);
		if (Main.myPlayer != Projectile.owner)
			return;

		BallTicks = 0f;
		State = Roll;
		Cooldown = 18f;
		int bounceDir = target.Center.X >= Projectile.Center.X ? -1 : 1;
		Projectile.velocity = new Vector2(bounceDir * 3.5f, -3.5f);
		Projectile.netUpdate = true;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (State != Return) {
			sandBallTexture ??= ModContent.Request<Texture2D>("Wispbound/Content/Projectiles/Desert/ScarabSandBall");
			Texture2D ball = sandBallTexture.Value;
			Vector2 ballPos = BallCenter;
			Color ballColor = Lighting.GetColor(ballPos.ToTileCoordinates());
			// The ball grows by gathering more sand around it, never by stretching.
			int clumps = (int)((BallScale - 1f) * 4f);
			for (int i = 0; i <= clumps; i++) {
				Vector2 off = i == clumps ? Vector2.Zero : (BallRotation + i * MathHelper.TwoPi / clumps).ToRotationVector2() * 9f * (BallScale - 1f);
				Main.EntitySpriteDraw(ball, ballPos + off - Main.screenPosition, null, ballColor, BallRotation, ball.Size() * 0.5f, 1f, SpriteEffects.None);
			}
		}

		Texture2D tex = TextureAssets.Projectile[Type].Value;
		Rectangle frame = tex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
		SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, lightColor,
			Projectile.rotation, frame.Size() * 0.5f, 1f, flip);
		return false;
	}

	private static void BurstBall(Vector2 center, float scale) {
		if (Main.dedServ)
			return;
		SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.5f, Pitch = 0.25f - scale * 0.12f }, center);
		int count = (int)(8 * scale);
		for (int i = 0; i < count; i++) {
			Vector2 speed = Main.rand.NextVector2Circular(3.2f * scale, 3.2f * scale);
			Dust dust = Dust.NewDustPerfect(center, DustID.Sand, speed, 80, default, 0.9f + scale * 0.2f);
			dust.noGravity = i % 3 == 0;
		}
	}
}

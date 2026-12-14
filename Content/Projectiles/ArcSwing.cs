using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles;

// A blade swung as a projectile: ai0 aim, ai1 duration in ticks signed by facing.
public abstract class ArcSwing : ModProjectile, IMarkSource
{
	public abstract Mark Mark { get; }
	protected abstract float Reach { get; }
	protected abstract Color EdgeColor { get; }
	protected abstract Color BodyColor { get; }
	// Where the cut starts and ends, in radians from the aim along the turn direction.
	protected virtual (float From, float To) Arc => (-1.5f, 1.5f);
	protected virtual int Turn => Facing;
	// The hilt inside the frame drawn.
	protected virtual Vector2 Grip => new(10f, 42f);
	protected int Facing => Math.Sign(Projectile.ai[1]);

	protected virtual float Ease(float progress) => MathHelper.SmoothStep(0f, 1f, progress);
	protected virtual Rectangle? Frame(Texture2D sheet) => null;
	protected virtual void Swinging() { }
	protected Vector2 Tip(float distance) => Projectile.Center + Projectile.rotation.ToRotationVector2() * distance;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.tileCollide = false;
		Projectile.ownerHitCheck = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		float duration = Math.Max(4f, Math.Abs(Projectile.ai[1]));
		if (!owner.active || owner.dead || Projectile.localAI[0] >= duration) {
			Projectile.Kill();
			return;
		}
		float progress = Projectile.localAI[0]++ / (duration - 1f);
		var (from, to) = Arc;
		Projectile.Center = owner.MountedCenter;
		Projectile.rotation = Projectile.ai[0] + MathHelper.Lerp(from, to, Ease(progress)) * Turn;
		owner.heldProj = Projectile.whoAmI;
		owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2);
		if (!Main.dedServ) Swinging();
	}

	public override bool? CanCutTiles() => false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		float point = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
			Tip(Reach), 14f, ref point);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = Facing;

	public override bool PreDraw(ref Color lightColor) {
		float swept = MathHelper.Clamp((Projectile.rotation - (Projectile.ai[0] + Arc.From * Turn)) * Turn, 0f, 1.6f);
		SwingSmear.Draw(Projectile.Center, Projectile.rotation, Turn, swept, Reach, EdgeColor, BodyColor, 0.85f);
		Texture2D sheet = TextureAssets.Projectile[Type].Value;
		Vector2 hand = Tip(8f) - Main.screenPosition + new Vector2(0f, Main.player[Projectile.owner].gfxOffY);
		DrawBlade(sheet, hand, lightColor);
		return false;
	}

	protected virtual void DrawBlade(Texture2D sheet, Vector2 at, Color color) =>
		Main.EntitySpriteDraw(sheet, at, Frame(sheet), color, Projectile.rotation + MathHelper.PiOver4, Grip,
			Projectile.scale, SpriteEffects.None);
}

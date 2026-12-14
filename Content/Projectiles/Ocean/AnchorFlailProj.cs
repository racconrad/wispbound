using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ocean;

public class AnchorFlailProj : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 28;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 180;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 14;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			Projectile.Kill();
			return;
		}
		owner.heldProj = Projectile.whoAmI;
		owner.itemTime = owner.itemAnimation = 2;
		int state = (int)Projectile.ai[0];
		if (state == 0) {
			// Spin around player while channeling, then launch on release.
			Projectile.timeLeft = 180;
			Projectile.ai[1] += 0.24f * owner.direction;
			Projectile.Center = owner.MountedCenter + Projectile.ai[1].ToRotationVector2() * 34f;
			Projectile.rotation = Projectile.ai[1] + MathHelper.PiOver2;
			if (Main.myPlayer == Projectile.owner && !owner.channel) {
				Projectile.ai[0] = 1f;
				Projectile.ai[1] = 0f;
				Projectile.velocity = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX) * 14f;
				Projectile.netUpdate = true;
			}
			return;
		}
		if (state == 1) {
			// Heavy iron anchor plunges downward once launched.
			Projectile.velocity.Y += 0.65f;
			Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
			if (++Projectile.ai[1] > 28f || Projectile.DistanceSQ(owner.MountedCenter) > 280f * 280f) {
				Projectile.tileCollide = false;
				if (Main.myPlayer == Projectile.owner) {
					Projectile.ai[0] = 2f;
					Projectile.netUpdate = true;
				}
			}
			return;
		}
		Vector2 back = owner.MountedCenter - Projectile.Center;
		if (back.Length() < 26f) {
			Projectile.Kill();
			return;
		}
		Projectile.velocity = back.SafeNormalize(Vector2.Zero) * 16f;
		Projectile.rotation = back.ToRotation() + MathHelper.PiOver2;
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		int state = (int)Projectile.ai[0];
		if (state == 0)
			modifiers.SourceDamage *= 0.6f;
		else if (state == 1 && Projectile.velocity.Y > 3f)
			modifiers.SourceDamage *= 1.35f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if ((int)Projectile.ai[0] == 1) {
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Splash, Projectile.Center);
				for (int i = 0; i < 10; i++)
					Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, -2.5f);
			}
			Projectile.tileCollide = false;
			if (Main.myPlayer == Projectile.owner) {
				Projectile.ai[0] = 2f;
				Projectile.netUpdate = true;
			}
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor) {
		Player owner = Main.player[Projectile.owner];
		Texture2D chain = TextureAssets.Chain.Value;
		Vector2 diff = Projectile.Center - owner.MountedCenter;
		float len = diff.Length();
		if (len < 6f)
			return true;
		Vector2 dir = diff / len;
		float rot = diff.ToRotation() - MathHelper.PiOver2;
		for (float d = 8f; d < len; d += 12f) {
			Vector2 pos = owner.MountedCenter + dir * d;
			Color col = Lighting.GetColor(pos.ToTileCoordinates());
			Main.EntitySpriteDraw(chain, pos - Main.screenPosition, null, col, rot, chain.Size() * 0.5f, 1f, SpriteEffects.None, 0);
		}
		return true;
	}
}

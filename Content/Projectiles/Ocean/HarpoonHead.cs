using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ocean;

public class HarpoonHead : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 2;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!Main.dedServ && Main.rand.NextBool(2))
			Dust.NewDustPerfect(Projectile.Center, Projectile.ai[0] == 0f ? DustID.Water : DustID.BubbleBurst_Blue,
				Main.rand.NextVector2Circular(1f, 1f), 0, default, 1.1f).noGravity = true;
		if (!owner.active || owner.dead || Projectile.DistanceSQ(owner.MountedCenter) > 1600f * 1600f) {
			Projectile.Kill();
			return;
		}
		if (Projectile.ai[0] == 0f) {
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (++Projectile.ai[1] > 20f || Projectile.DistanceSQ(owner.MountedCenter) > 340f * 340f) {
				Projectile.tileCollide = false;
				if (Main.myPlayer == Projectile.owner) {
					Projectile.ai[0] = 1f;
					Projectile.netUpdate = true;
				}
			}
			return;
		}
		Vector2 toOwner = owner.MountedCenter - Projectile.Center;
		if (toOwner.Length() < 24f) {
			Projectile.Kill();
			return;
		}
		Projectile.velocity = toOwner.SafeNormalize(Vector2.Zero) * 18f;
		Projectile.rotation = (-toOwner).ToRotation();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Player owner = Main.player[Projectile.owner];
		Vector2 pull = (owner.Center - target.Center).SafeNormalize(Vector2.UnitX);
		if (!target.boss && target.knockBackResist > 0f) {
			target.velocity = pull * 10.5f + new Vector2(0f, -2.5f);
			target.netUpdate = true;
		}
		else if (target.boss) {
			owner.velocity = Vector2.Lerp(owner.velocity, -pull * 7f, 0.35f);
		}
		Projectile.ai[0] = 1f;
		Projectile.tileCollide = false;
		Projectile.netUpdate = true;
		Reel(target.Center, pull);
	}

	// Spray at the barb and a stream of drops showing the way it is reeled.
	private static void Reel(Vector2 from, Vector2 pull) {
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Splash with { Volume = 0.6f, Pitch = 0.4f }, from);
		for (int i = 0; i < 10; i++) {
			Dust.NewDustPerfect(from + pull * (i * 9f), DustID.Water, pull * (4f + i * 0.5f), 0, default, 1.3f).noGravity = true;
			Dust.NewDustPerfect(from, DustID.BubbleBurst_Blue, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.2f).noGravity = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.tileCollide = false;
		if (Main.myPlayer == Projectile.owner) {
			Projectile.ai[0] = 1f;
			Projectile.netUpdate = true;
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor) {
		Player owner = Main.player[Projectile.owner];
		Texture2D head = TextureAssets.Projectile[Type].Value;
		for (int i = Projectile.oldPos.Length - 1; i >= 1; i--) {
			if (Projectile.oldPos[i] == Vector2.Zero) continue;
			Main.EntitySpriteDraw(head, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, null, lightColor * (0.5f * (1f - i / 6f)),
				Projectile.oldRot[i], head.Size() / 2f, 1f, SpriteEffects.None);
		}
		Texture2D chain = TextureAssets.Chain3.Value;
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

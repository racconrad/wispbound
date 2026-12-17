using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Ocean;

namespace Wispbound.Content.Projectiles.Ocean;

public class DrownedSailor : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override void SetDefaults() {
		Projectile.width = 22;
		Projectile.height = 30;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	public override bool? CanCutTiles() => false;
	public override bool MinionContactDamage() => true;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!Minions.Keep(Projectile, ModContent.BuffType<DrownedSailorBuff>()))
			return;
		bool wetBoost = owner.wet || Projectile.wet || Main.raining;
		Projectile.localNPCHitCooldown = wetBoost ? 22 : 30;
		Projectile.frame = ((int)++Projectile.frameCounter / (wetBoost ? 8 : 12)) % 2;

		NPC target = Minions.Target(Projectile, Projectile.Center, 520f, 520f);
		Vector2 goal = target != null
			? target.Center
			: owner.Center + new Vector2(-owner.direction * (36 + Projectile.minionPos * 20), -18);
		Vector2 toGoal = goal - Projectile.Center;
		float dist = toGoal.Length();
		float speed = (target != null ? 9.5f : 7.5f) * (wetBoost ? 1.25f : 1f);
		if (dist > 14f)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, toGoal / dist * speed, 0.12f);
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
		if (!Main.dedServ) Drip(wetBoost);
	}

	// A sailor always drips; in water or rain it trails bubbles and spray, so the speed-up can be seen.
	private void Drip(bool boosted) {
		if (Main.rand.NextBool(boosted ? 3 : 8))
			Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, 0.6f, 0, default, 1.2f);
		if (boosted && Main.rand.NextBool(4))
			Dust.NewDustPerfect(Projectile.Center, DustID.BubbleBurst_Blue, -Projectile.velocity * 0.15f + new Vector2(0f, -0.5f), 0, default, 1f).noGravity = true;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.dedServ) return;
		for (int i = 0; i < 8; i++)
			Dust.NewDustPerfect(target.Center, DustID.Water, Main.rand.NextVector2Circular(4f, 4f) + new Vector2(0f, -2f), 0, default, 1.3f).noGravity = i % 2 == 0;
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D texture = TextureAssets.Projectile[Type].Value;
		Rectangle frame = texture.Frame(1, 2, 0, Projectile.frame);
		SpriteEffects flip = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		for (int i = Projectile.oldPos.Length - 1; i >= 1; i--) {
			if (Projectile.oldPos[i] == Vector2.Zero) continue;
			Main.EntitySpriteDraw(texture, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, frame, lightColor * (0.35f * (1f - i / 6f)),
				0f, frame.Size() / 2f, 1f, flip);
		}
		return true;
	}
}

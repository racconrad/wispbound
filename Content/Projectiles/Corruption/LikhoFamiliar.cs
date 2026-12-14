using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Corruption;

namespace Wispbound.Content.Projectiles.Corruption;

public class LikhoFamiliar : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
	}

	public override bool? CanCutTiles() => false;
	public override bool MinionContactDamage() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!Minions.Keep(Projectile, ModContent.BuffType<LikhoFamiliarBuff>()))
			return;
		Projectile.frame = ((int)++Projectile.frameCounter / 14) % 2;

		Vector2 idle = owner.Center + new Vector2(-owner.direction * (32 + Projectile.minionPos * 20), -44 - (Projectile.minionPos % 2) * 14);
		Vector2 diff = idle - Projectile.Center;
		if (diff.Length() > 10f)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, diff.SafeNormalize(Vector2.Zero) * 8.5f, 0.12f);
		else
			Projectile.velocity *= 0.85f;

		NPC target = Minions.Target(Projectile, Projectile.Center, 480f, 480f,
			npc => Collision.CanHitLine(Projectile.Center, 1, 1, npc.Center, 1, 1));
		if (target == null)
			return;
		Projectile.spriteDirection = target.Center.X >= Projectile.Center.X ? 1 : -1;
		bool snap = Projectile.ai[1] > 0f && Projectile.ai[0] >= 24f;
		if (Projectile.ai[1] > 0f)
			Projectile.ai[1] = 0f;
		if (++Projectile.ai[0] >= 48f || snap) {
			Projectile.ai[0] = 0f;
			if (Main.myPlayer == Projectile.owner) {
				Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
					ModContent.ProjectileType<LikhoHexBolt>(), Projectile.damage, 1.5f, Projectile.owner);
			}
		}
	}
}

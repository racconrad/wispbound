using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Geode;

namespace Wispbound.Content.Projectiles.Geode;

public class StoneflowerPetal : ModProjectile, IMarkSource
{
	private ref float DashTicks => ref Projectile.ai[2];
	public Mark Mark => Mark.Shard;

	public override void SetStaticDefaults() {
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 18;
		Projectile.height = 22;
		Projectile.friendly = Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 0.5f;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 32;
	}

	private static float OrbitPhase => Main.GameUpdateCount % 120;

	public override void OnSpawn(IEntitySource source) => Projectile.ai[0] = OrbitPhase;

	public override bool MinionContactDamage() => true;
	public override bool? CanCutTiles() => false;

	public void Bloom(Vector2 target) {
		Projectile.ai[0] = target.X;
		Projectile.ai[1] = target.Y;
		DashTicks = 30f;
		System.Array.Clear(Projectile.localNPCImmunity);
		Projectile.netUpdate = true;
	}

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (!player.active || player.dead) {
			player.ClearBuff(ModContent.BuffType<StoneflowerBuff>());
			Projectile.Kill();
			return;
		}
		if (player.HasBuff<StoneflowerBuff>())
			Projectile.timeLeft = 2;

		if (DashTicks > 0f) {
			Vector2 delta = new Vector2(Projectile.ai[0], Projectile.ai[1]) - Projectile.Center;
			Projectile.velocity = delta.SafeNormalize(Vector2.Zero) * System.Math.Min(delta.Length(), 30f);
			if (--DashTicks == 0f) {
				Projectile.ai[0] = OrbitPhase;
				if (Main.myPlayer == Projectile.owner)
					Projectile.netUpdate = true;
			}
		}
		else {
			Orbit(player);
		}

		if (!Main.dedServ) {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.12f, 0.15f, DashTicks > 0f ? 0.55f : 0.25f);
		}
	}

	private void Orbit(Player player) {
		int order = 0;
		int count = 0;
		foreach (Projectile petal in Main.ActiveProjectiles) {
			if (petal.owner == Projectile.owner && petal.type == Type) {
				count++;
				if (petal.identity < Projectile.identity)
					order++;
			}
		}

		if (Main.myPlayer == Projectile.owner) {
			Projectile.ai[0] = OrbitPhase;
			if (OrbitPhase == 0f)
				Projectile.netUpdate = true;
		}
		else {
			Projectile.ai[0] = (Projectile.ai[0] + 1f) % 120f;
		}
		float angle = Projectile.ai[0] * (MathHelper.TwoPi / 120f) + order * (MathHelper.TwoPi / System.Math.Max(1, count));
		Vector2 offset = angle.ToRotationVector2() * new Vector2(58f, 53f);
		Vector2 delta = player.Center + offset - Projectile.Center;
		if (delta.LengthSquared() > 1200f * 1200f && Main.myPlayer == Projectile.owner) {
			Projectile.Center = player.Center + offset;
			Projectile.netUpdate = true;
		}
		Projectile.velocity = delta.SafeNormalize(Vector2.Zero) * System.Math.Min(delta.Length() * 0.24f, 19f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= DashTicks > 0f ? 1.75f : 0.70f;
	public override Color? GetAlpha(Color lightColor) => DashTicks > 0f ? Color.White : null;
}

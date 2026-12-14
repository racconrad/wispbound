using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hollow;

public class CasketShade : ModProjectile, IMarkSource
{
	private const int Fade = 45;
	private int Tier => (int)Projectile.ai[0];
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() {
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.CultistIsResistantTo[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = Projectile.minion = true;
		Projectile.minionSlots = 0f;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 900;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 36;
	}

	public override bool MinionContactDamage() => true;
	public override bool? CanCutTiles() => false;
	public override Color? GetAlpha(Color lightColor) => Color.White * System.Math.Min(1f, Projectile.timeLeft / (float)Fade);

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (!player.active || player.dead) {
			Projectile.Kill();
			return;
		}

		if (Main.myPlayer == Projectile.owner)
			Steer(player);
		if (!Main.dedServ) {
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			Projectile.spriteDirection = Projectile.velocity.X < 0f ? -1 : 1;
			Lighting.AddLight(Projectile.Center, 0.08f * Tier, 0.1f * Tier, 0.3f);
		}
	}

	private void Steer(Player player) {
		NPC target = Projectile.OwnerMinionAttackTargetNPC;
		if (target == null || !target.CanBeChasedBy(Projectile) || target.Distance(player.Center) > 900f)
			target = Nearest(700f);

		float speed = 8f + 2f * Tier;
		Vector2 goal = target != null ? target.Center : player.Center + new Vector2((Tier - 2) * 50f, -64f);
		Vector2 reach = goal - Projectile.Center;
		Vector2 desired = reach.SafeNormalize(Vector2.Zero) * (target != null ? speed : System.Math.Min(speed, reach.Length() * 0.12f));
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
		if (Projectile.timeLeft % 15 == 0)
			Projectile.netUpdate = true;
	}

	private NPC Nearest(float range) {
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.Distance(Projectile.Center);
			if (distance < range && npc.CanBeChasedBy(Projectile)) {
				range = distance;
				best = npc;
			}
		}
		return best;
	}
}

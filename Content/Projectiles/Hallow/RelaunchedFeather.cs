using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Hallow;

/// <summary>Picked-up feather relaunched with class-specific perks (pierce, crit, burst, or summon empower).</summary>
public class RelaunchedFeather : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;
	private int Style => (int)Projectile.ai[0];
	private bool configured;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.tileCollide = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 90;
		Projectile.extraUpdates = 1;
	}

	public override void AI() {
		if (!configured) {
			configured = true;
			ConfigureByStyle();
		}

		NPC target = FindTarget();
		if (target != null) {
			Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.14f);
		}

		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.7f, 0.45f, 0.35f);
		if (Main.netMode != NetmodeID.Server)
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(0.15f, 0.15f),
				DustID.TintableDustLighted, FallenFeather.Gold, 1f);
	}

	private void ConfigureByStyle() {
		switch (Style) {
			case FallenFeather.StyleMelee:
				Projectile.DamageType = DamageClass.Melee;
				Projectile.penetrate = 3;
				Projectile.usesLocalNPCImmunity = true;
				Projectile.localNPCHitCooldown = 10;
				break;
			case FallenFeather.StyleRanged:
				Projectile.DamageType = DamageClass.Ranged;
				Projectile.CritChance += 25;
				break;
			case FallenFeather.StyleMagic:
				Projectile.DamageType = DamageClass.Magic;
				break;
			default:
				Projectile.DamageType = DamageClass.Summon;
				Projectile.tileCollide = false;
				break;
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Style != FallenFeather.StyleMagic || Main.myPlayer != Projectile.owner)
			return;
		// Magic relaunched feathers pop into a radiant prism burst around the target.
		foreach (NPC other in Main.ActiveNPCs) {
			if (other.whoAmI != target.whoAmI && other.CanBeChasedBy(Projectile) && other.Distance(target.Center) < 96f)
				Main.player[Projectile.owner].ApplyDamageToNPC(other, damageDone / 2, 2f, Projectile.direction, false, DamageClass.Magic, true);
		}
	}

	public override void OnKill(int timeLeft) {
		if (Main.netMode == NetmodeID.Server)
			return;
		for (int i = 0; i < 8; i++)
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(3.5f, 3.5f),
				DustID.TintableDustLighted, FallenFeather.Gold, 1f);
	}

	private NPC FindTarget() {
		NPC best = null;
		float bestDist = 420f;
		foreach (NPC npc in Main.ActiveNPCs) {
			float d = npc.Distance(Projectile.Center);
			if (d < bestDist && npc.CanBeChasedBy(Projectile)) {
				bestDist = d;
				best = npc;
			}
		}
		return best;
	}
}

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Flails;

// What a full-spin throw adds on the first thing it lands on. Runs on the owner.
internal static class FlailEffects
{
	public static void Strike(Projectile flail, NPC target) {
		Vector2 at = target.Center;
		int damage = (int)(flail.damage * FlailRules.Secondary);
		new RingParticle(at, new Color(255, 120, 70), 8f, 120f, 22).Emit();
		SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.2f, Volume = 0.6f }, at);
		switch (flail.type) {
			case ProjectileID.Mace:
				Daze(target);
				break;
			case ProjectileID.FlamingMace:
				for (int i = -1; i <= 1; i++) Child(flail, ProjectileID.MolotovFire, at, new Vector2(i * 3f, -3f), damage);
				break;
			case ProjectileID.BallOHurt:
				for (int i = 0; i < 3; i++) Child(flail, ProjectileID.TinyEater, at, Main.rand.NextVector2CircularEdge(6f, 6f), damage);
				break;
			case ProjectileID.TheMeatball:
				Main.player[flail.owner].Heal(3);
				for (int i = 0; i < 24; i++) Dust.NewDustPerfect(at, DustID.Blood, Main.rand.NextVector2Circular(7f, 7f), 0, default, 1.6f);
				break;
			case ProjectileID.BlueMoon:
				Rain(flail, ProjectileID.Starfury, at, 3, damage);
				break;
			case ProjectileID.Sunfury:
				Child(flail, ProjectileID.InfernoFriendlyBlast, at, Vector2.Zero, damage);
				break;
			case ProjectileID.TheDaoofPow:
				foreach (NPC other in Main.ActiveNPCs)
					if (other.CanBeChasedBy() && other.Distance(at) < 200f) other.AddBuff(BuffID.Confused, 180);
				new RingParticle(at, new Color(190, 120, 255), 10f, 200f, 28).Emit();
				break;
			case ProjectileID.FlowerPow:
				for (int i = 0; i < 8; i++) Child(flail, ProjectileID.FlowerPowPetal, at, (i * MathHelper.PiOver4).ToRotationVector2() * 8f, damage);
				break;
			default:
				Rain(flail, ProjectileID.BloodRain, at, 8, damage);
				break;
		}
	}

	// Small ones are stopped in their tracks and left confused; bosses shrug it off.
	private static void Daze(NPC target) {
		if (target.boss || target.knockBackResist <= 0f) return;
		target.AddBuff(ModContent.BuffType<DazedBuff>(), 90);
		target.AddBuff(BuffID.Confused, 90);
	}

	private static void Rain(Projectile flail, int type, Vector2 at, int count, int damage) {
		for (int i = 0; i < count; i++) {
			Vector2 from = at + new Vector2(Main.rand.NextFloat(-90f, 90f), -420f - i * 30f);
			Child(flail, type, from, (at - from).SafeNormalize(Vector2.UnitY) * 14f, damage);
		}
	}

	private static void Child(Projectile flail, int type, Vector2 at, Vector2 velocity, int damage) =>
		Projectile.NewProjectile(flail.GetSource_FromThis(), at, velocity, type, damage, 2f, flail.owner);
}

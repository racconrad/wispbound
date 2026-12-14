using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Geode;

// Every fourth shot: a prism that ricochets between enemies, leaving a ray behind each leg.
public class SlingPrism : ModProjectile, IMarkSource
{
	private const int MaxHits = 4;
	private const float HopRange = 500f;
	private static readonly Color[] Rays = [new(249, 101, 189), new(48, 253, 255), new(164, 109, 224), new(255, 215, 70)];
	private Vector2 last;
	private int hits;

	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.friendly = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 150;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		if (last == Vector2.Zero) last = Projectile.Center;
		Projectile.rotation += 0.25f * (Projectile.velocity.X >= 0f ? 1f : -1f);
		int index = (int)Projectile.ai[0] - 1;
		if (index >= 0 && index < Main.maxNPCs && Main.npc[index].active)
			Projectile.velocity = (Main.npc[index].Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f;
		if (Main.dedServ) return;
		Lighting.AddLight(Projectile.Center, 0.4f, 0.35f, 0.6f);
		FlakeParticle.Spawn(Flake.Grain, Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), Vector2.Zero,
			Rays[Main.rand.Next(Rays.Length)], 18, 0f);
	}

	// shortcut: the rays are drawn on the owner's client only; sync them if multiplayer needs to see them.
	private void Ray(Vector2 to, int leg) {
		if (Main.dedServ) return;
		BeamParticle.Spawn(last, to, Rays[leg % Rays.Length]);
		last = to;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Projectile.owner != Main.myPlayer) return;
		Ray(target.Center, hits);
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item27, target.Center);
			new RingParticle(target.Center, Rays[hits % Rays.Length], 4f, 34f, 14).Emit();
		}
		NPC next = null;
		float best = HopRange * HopRange;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = Vector2.DistanceSquared(npc.Center, target.Center);
			if (distance < best && Projectile.localNPCImmunity[npc.whoAmI] == 0 && npc.whoAmI != target.whoAmI
				&& npc.CanBeChasedBy(Projectile) && Collision.CanHitLine(target.Center, 1, 1, npc.Center, 1, 1)) {
				best = distance;
				next = npc;
			}
		}
		if (++hits >= MaxHits || next == null) {
			Projectile.Kill();
			return;
		}
		Projectile.ai[0] = next.whoAmI + 1;
		Projectile.netUpdate = true;
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ) return;
		foreach (Color color in Rays)
			FlakeParticle.Spray(Flake.Grain, Projectile.Center, color, 4, 3.5f, 0.15f);
	}
}

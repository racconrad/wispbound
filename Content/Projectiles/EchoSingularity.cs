using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	// Lingering void echo left by EchoCore: gently pulls non-boss foes inward, then pops with a Void pulse.
	public class EchoSingularity : ModProjectile, IMarkSource
	{
		private const float PullRadius = 152f;
		private const float PopRadius = 136f;

		public Mark Mark => Mark.Void;
		public override string Texture => "Wispbound/Content/Projectiles/VoidOrb";

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 90;
		}

		public override bool? CanDamage() => false;
		public override bool? CanCutTiles() => false;

		public override void AI() {
			Projectile.rotation -= 0.14f;
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!npc.CanBeChasedBy(Projectile) || npc.boss || npc.knockBackResist <= 0f)
						continue;
					Vector2 delta = Projectile.Center - npc.Center;
					float dist = delta.Length();
					if (dist > PullRadius || dist < 8f)
						continue;
					npc.velocity += delta / dist * 0.42f * npc.knockBackResist;
					if (Main.netMode == NetmodeID.Server && (Main.GameUpdateCount + (ulong)npc.whoAmI) % 6 == 0)
						npc.netUpdate = true;
				}
			}

			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, 0.3f, 0.12f, 0.55f);
				if (Main.rand.NextBool(2)) {
					Vector2 offset = Main.rand.NextVector2CircularEdge(PullRadius * 0.55f, PullRadius * 0.55f);
					Dust d = Dust.NewDustPerfect(Projectile.Center + offset, DustID.Shadowflame, -offset * 0.05f, 80, default, 1.1f);
					d.noGravity = true;
				}
			}
		}

		public override void OnKill(int timeLeft) {
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item103 with { Pitch = -0.25f, Volume = 0.65f }, Projectile.Center);
				ResonanceVisualSystem.AddRing(Projectile.Center, Resonance.ColorFor(Mark.Void), PopRadius);
			}
			if (Projectile.owner != Main.myPlayer)
				return;

			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead)
				return;

			float rSq = PopRadius * PopRadius;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy(Projectile) || Vector2.DistanceSquared(npc.Center, Projectile.Center) > rSq)
					continue;
				int dir = npc.Center.X >= Projectile.Center.X ? 1 : -1;
				owner.ApplyDamageToNPC(npc, System.Math.Max(1, Projectile.damage), 2f, dir, false, DamageClass.Generic);
				Resonance.Apply(npc, Mark.Void, Projectile.owner, System.Math.Max(1, Projectile.damage));
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * 0.85f;
	}
}

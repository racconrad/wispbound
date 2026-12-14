using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Resonance
{
	public static partial class ReactionEffects
	{
		private static void Burst(NPC npc, int owner, int damage, Color color, int count, int mode) {
			for (int i = 0; i < count; i++) {
				float angle = MathHelper.TwoPi * i / count;
				float speed = mode == 0 ? 10f : 8f;
				Bolt(npc, npc.Center, angle.ToRotationVector2() * speed, owner, damage, color, mode);
			}
		}

		private static void Storm(NPC primary, int owner, int damage, Color color, int count, float rMult) {
			var targets = new List<NPC>();
			foreach (NPC npc in Main.ActiveNPCs) {
				if (Nearby(npc, primary.Center, rMult * 1.25f)) targets.Add(npc);
			}
			if (targets.Count == 0) return;
			for (int i = 0; i < count; i++) {
				NPC target = targets[Main.rand.Next(targets.Count)];
				Vector2 pos = target.Center + new Vector2(Main.rand.NextFloat(-64f, 64f), -180f);
				Vector2 vel = (target.Center - pos).SafeNormalize(Vector2.UnitY) * 14f;
				Bolt(primary, pos, vel, owner, damage, color, 2);
			}
		}

		private static void Vortex(NPC primary, int owner, int damage, Color color) =>
			Bolt(primary, primary.Center, Vector2.Zero, owner, damage, color, 3);

		private static void Salvo(Player player, NPC target, int owner, int damage, Color color) {
			Vector2 dir = (target.Center - player.Center).SafeNormalize(Vector2.UnitX);
			for (int i = -1; i <= 1; i += 2) {
				Vector2 vel = dir.RotatedBy(0.14f * i) * 13f;
				Bolt(target, player.Center, vel, owner, damage, color, 1);
			}
		}

		private static void PackStrikes(NPC target, int owner, int damage, Color color) {
			int spawned = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner != owner || (!p.minion && !p.sentry)) continue;
				if (Vector2.DistanceSquared(p.Center, target.Center) > 600f * 600f) continue;
				Vector2 vel = (target.Center - p.Center).SafeNormalize(Vector2.UnitY) * 12f;
				Bolt(target, p.Center, vel, owner, damage, color, 1);
				if (++spawned >= 4) break;
			}
		}

		private static void Bolt(NPC source, Vector2 position, Vector2 velocity, int owner, int damage, Color color, int mode) {
			int active = 0;
			foreach (Projectile _ in Main.ActiveProjectiles) {
				if (++active >= Main.maxProjectiles - 50) return;
			}
			float hue = Main.rgbToHsl(color).X;
			if (Main.netMode == NetmodeID.Server) ResonanceNet.SendBolt(source.whoAmI, owner, position, velocity, damage, mode, hue);
			else SpawnBolt(source, position, velocity, owner, damage, mode, hue);
		}

		internal static void SpawnBolt(NPC source, Vector2 position, Vector2 velocity, int owner, int damage, int mode, float hue) {
			Projectile.NewProjectile(source.GetSource_FromAI(), position, velocity,
				ModContent.ProjectileType<ReactionBolt>(), Math.Max(1, damage), 1f, owner,
				mode, hue);
		}
	}
}

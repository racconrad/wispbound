using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Resonance.Forms
{
	// The equipped Form adds an attack to weapon hits. These hit hooks only run for the owner.
	public class FormPlayer : ModPlayer
	{
		private int cooldown;
		internal int voidCharge;

		public bool Ready => cooldown <= 0;

		// Each form scales over its three ranks: (rank I, II, III).
		private static T By<T>(int rank, T one, T two, T three) => rank >= 3 ? three : rank == 2 ? two : one;

		private ResonancePlayer Gear => Player.GetModPlayer<ResonancePlayer>();

		public Mark Form {
			get {
				for (int i = 0; i < 5; i++)
					if (Gear.Rank(GearInfo.Of(GearRole.Form, i)) > 0) return (Mark)(i + 1);
				return Mark.None;
			}
		}

		public override void PostUpdate() {
			if (cooldown > 0) cooldown--;
		}

		public override void UpdateDead() => voidCharge = 0;

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			if (MarkResolver.IsEligible(item)) Trigger(target, damageDone);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (proj.ModProjectile is FormStrike or ReactionBolt or EchoSingularity || proj.trap || proj.npcProj
				|| proj.GetGlobalProjectile<ResonanceGlobalProjectile>().Ineligible) return;
			Trigger(target, damageDone);
		}

		private void Trigger(NPC target, int damage) {
			if (target.friendly || target.lifeMax <= 5) return;
			Mark form = Form;
			if (form == Mark.None) return;
			int rank = Gear.Rank(GearInfo.Of(GearRole.Form, (int)form - 1));
			switch (form) {
				case Mark.Haunt when cooldown <= 0:
					cooldown = By(rank, 45, 36, 28);
					int side = target.Center.X >= Player.Center.X ? 1 : -1;
					Spawn(Mark.Haunt, target, target.Center + new Vector2(side * (target.width * 0.5f + 90f), 0f),
						new Vector2(-side * 12f, 0f), damage * By(rank, 0.4f, 0.6f, 0.8f));
					break;
				case Mark.Spore when cooldown <= 0:
					cooldown = By(rank, 60, 50, 40);
					Stick(Mark.Spore, target, damage * By(rank, 0.5f, 0.7f, 0.9f));
					break;
				case Mark.Shard:
					PlantOrShatter(target, damage * By(rank, 0.6f, 0.8f, 1f));
					break;
				case Mark.Static when cooldown <= 0:
					Arc(target, damage * By(rank, 0.35f, 0.5f, 0.65f), By(rank, 2, 3, 4));
					break;
				case Mark.Void when cooldown <= 0:
					cooldown = 8;
					if (++voidCharge < By(rank, 6, 5, 4)) break;
					voidCharge = 0;
					Spawn(Mark.Void, target, target.Center, Vector2.Zero, damage * By(rank, 1.2f, 1.5f, 1.8f));
					break;
			}
		}

		// Stuck strikes keep their offset from the target in velocity.
		private void Stick(Mark mark, NPC target, float damage) {
			Vector2 offset = Main.rand.NextVector2Circular(target.width * 0.3f, target.height * 0.3f);
			Spawn(mark, target, target.Center + offset, offset, damage);
		}

		private void PlantOrShatter(NPC target, float damage) {
			int type = ModContent.ProjectileType<FormStrike>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner != Player.whoAmI || p.type != type || (int)p.ai[0] != (int)Mark.Shard || (int)p.ai[1] != target.whoAmI)
					continue;
				if (p.ai[2] == 0f && p.localAI[0] >= 12f) {
					p.ai[2] = 1f;
					p.netUpdate = true;
				}
				return;
			}
			Stick(Mark.Shard, target, damage);
		}

		private void Arc(NPC source, float damage, int maxJumps) {
			int jumps = 0;
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.whoAmI == source.whoAmI || !other.CanBeChasedBy()
					|| Vector2.DistanceSquared(other.Center, source.Center) > 224f * 224f) continue;
				Spawn(Mark.Static, other, other.Center, source.Center - other.Center, damage);
				if (++jumps >= maxJumps) break;
			}
			if (jumps > 0) cooldown = 30;
		}

		private void Spawn(Mark mark, NPC target, Vector2 position, Vector2 velocity, float damage) =>
			Projectile.NewProjectile(Player.GetSource_Misc("WispboundForm"), position, velocity,
				ModContent.ProjectileType<FormStrike>(), Math.Max(1, (int)damage), 2f, Player.whoAmI,
				(int)mark, target.whoAmI);
	}
}

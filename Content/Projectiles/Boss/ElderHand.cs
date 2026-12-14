using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Boss;

namespace Wispbound.Content.Projectiles.Boss
{
	// One of the Elder Wisp's floating skeletal arms. ai[0] the boss, ai[1] the side (-1 left, 1 right).
	// Both hands face the player. The right one carries the lantern by its ring; in the hands attack each lunges in turn
	// and sometimes both strike together (see Starts).
	public partial class ElderHand : ModProjectile
	{
		public const int Rest = 0, Reach = 6, Fire = 7, Fist = 8, Point = 9;
		private const int Wind = 44, Strike = 22, Cycle = 86;

		// Strike start ticks inside the hands attack, [phase][side: left, right]. A tick in both lists is a clap.
		private static readonly int[][][] Starts = {
			new[] { new[] { 0, 172 }, new[] { 86, 172 } },
			new[] { new[] { 0, 120, 210, 300 }, new[] { 60, 120, 240, 300 } },
		};

		public static int Length(bool second) => second ? 420 : 290;

		private int Side => (int)Projectile.ai[1];
		private int pose;
		private bool holding, chained;
		private Vector2 aim = Vector2.UnitX;

		public override void SetStaticDefaults() => Main.projFrames[Type] = 10;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 48;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
		}

		public override bool? CanDamage() => pose == Fist && !holding ? null : false;

		// Only the knuckles hurt: a disc a little way ahead of the wrist along the strike.
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
			Utils.CenteredRectangle(Projectile.Center + aim * 46f, new Vector2(44f)).Intersects(targetHitbox);

		public override void AI() {
			NPC boss = Main.npc[(int)Projectile.ai[0]];
			if (!boss.active || boss.ModNPC is not ElderWisp wisp) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;
			Player player = Main.player[boss.target];
			Vector2 rest = boss.Center + new Vector2(Side * 84f, 18f + MathF.Sin(Main.GameUpdateCount * 0.06f + Side) * 6f);
			Vector2 goal = rest;
			pose = Rest;
			holding = chained = false;
			aim = player.Center - Projectile.Center;
			float speed = 0.12f;

			if (wisp.HandsAttack) Lunges(wisp, player, rest, ref goal, ref speed);
			else if (wisp.Dashing && Side < 0) {
				// the free hand claws ahead of the charge
				aim = boss.velocity;
				goal = boss.Center + aim.SafeNormalize(Vector2.UnitX) * 70f;
				pose = Reach;
				speed = 0.4f;
			}
			else if (Side > 0) {
				holding = true;
				pose = Fist;
				goal = wisp.Grip + new Vector2(Side < 0 ? -14f : 0f, 0f);
				speed = 0.45f;
				chained = wisp.LanternChained;
				if (chained) aim = wisp.LanternPos - goal;
			}
			aim = aim.SafeNormalize(Vector2.UnitX);
			Projectile.Center = Vector2.Lerp(Projectile.Center, goal, speed);
			Projectile.frame = pose == Rest ? (int)(Main.GameUpdateCount / 6 + (Side > 0 ? 3 : 0)) % 6 : pose;
			Effects(wisp);
		}

		private void Lunges(ElderWisp wisp, Player player, Vector2 rest, ref Vector2 goal, ref float speed) {
			bool second = wisp.InSecondPhase;
			float t = wisp.AttackTimer;
			foreach (int start in Starts[second ? 1 : 0][Side < 0 ? 0 : 1]) {
				float local = t - start;
				if (local < 0 || local >= Cycle) continue;
				if (local < Wind) {
					// drawn back and pointing at the player, tracking until the strike
					goal = rest + aim.SafeNormalize(Vector2.UnitX) * -34f + new Vector2(0f, -24f);
					pose = second ? Fire : Point;
					Projectile.localAI[0] = player.Center.X;
					Projectile.localAI[1] = player.Center.Y;
				}
				else if (local < Wind + Strike) {
					Vector2 target = new(Projectile.localAI[0], Projectile.localAI[1]);
					aim = target - rest;
					goal = target - aim.SafeNormalize(Vector2.UnitX) * 40f;
					pose = Fist;
					speed = 0.4f;
					if (local == Wind) SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.3f }, Projectile.Center);
					if (local == Wind + Strike - 1 && !Main.dedServ)
						ElderFx.Blast(target, second, Array.IndexOf(Starts[second ? 1 : 0][Side < 0 ? 1 : 0], start) >= 0 ? 1.6f : 1.1f);
					// a joint strike ends in a clap: a flare bursts between the two hands
					if (local == Wind + Strike - 1 && Side < 0 && Array.IndexOf(Starts[second ? 1 : 0][1], start) >= 0 && Main.netMode != NetmodeID.MultiplayerClient)
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), target, Vector2.Zero,
							ModContent.ProjectileType<LanternPulse>(), Projectile.damage, 0f, Main.myPlayer);
				}
				else speed = 0.2f;
				return;
			}
		}

		// Dark smoke always trails off the bones; strikes add sparks of cold fire, phase 2 turns the fire violet.
		private void Effects(ElderWisp wisp) {
			if (Main.dedServ) return;
			Color fire = wisp.InSecondPhase ? BossColors.ElderViolet : BossColors.ElderTeal;
			Color smoke = wisp.InSecondPhase ? new Color(34, 14, 52) : new Color(12, 10, 20);
			bool striking = pose == Fist && !holding;
			bool second = wisp.InSecondPhase;
			// the drawn-back hand gathers fire at its fingertips; the striking one drags a tail of it
			if (pose is Point or Fire && !holding) ElderFx.Inhale(Projectile.Center + aim * 40f, 50f, 1, second);
			if (pose is Point or Fire && !holding) ElderFx.Burn(Projectile.Center + aim * 44f, Vector2.Zero, second, 1.4f, 1, 5f, 1.5f);
			if (striking) ElderFx.Trail(Projectile.Center + aim * 40f, aim * 22f, second, 4);
			if (pose == Rest && Main.GameUpdateCount % 5 == 0) ElderFx.Burn(Projectile.Center + new Vector2(0f, 38f), Vector2.Zero, second, 1.1f, 1, 10f, 0.6f);
			for (int i = 0; i < (striking ? 3 : 1); i++)
				new SmokeParticle(Projectile.Center + aim * 20f + Main.rand.NextVector2Circular(12f, 12f), new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(0.3f, 1.1f)),
					smoke * NPCs.Boss.ElderFx.Shade, 0.5f, 1.8f, 40).Emit();
			if (striking)
				new SparkParticle(Projectile.Center + aim * 46f + Main.rand.NextVector2Circular(10f, 10f), -aim * 3f, fire, 0.9f, 16).Emit();
			else if (pose != Rest && Main.rand.NextBool(2))
				new GlowParticle(Projectile.Center + aim * 30f + Main.rand.NextVector2Circular(8f, 8f), new Vector2(0f, -1f), fire, 0.45f, 22).Emit();
			Lighting.AddLight(Projectile.Center, fire.ToVector3() * (striking ? 0.45f : 0.2f));
		}
	}
}

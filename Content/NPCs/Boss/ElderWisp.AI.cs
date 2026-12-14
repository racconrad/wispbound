using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Content.NPCs.Boss
{
	public partial class ElderWisp
	{
		private bool HasTarget() => NPC.target >= 0 && NPC.target < Main.maxPlayers &&
			Main.player[NPC.target].active && !Main.player[NPC.target].dead;

		public override void AI() {
			bool authority = Main.netMode != NetmodeID.MultiplayerClient;
			NPC.ShowNameOnHover = !Hidden;
			// GetAlpha keeps the sprite opaque; Opacity near 0 only hides the shared glow that would expose the hidden specter.
			NPC.alpha = Hidden ? 254 : 0;

			if (!HasTarget()) {
				NPC.TargetClosest();
				if (authority) {
					NPC.netUpdate = true;
				}
			}
			if (!HasTarget() || Main.dayTime) {
				NPC.velocity.X *= 0.98f;
				NPC.velocity.Y -= 0.2f;
				NPC.EncourageDespawn(10);
				// The fight restarts if a target returns.
				lantern = Vector2.Zero;
				NPC.localAI[0] = 0f;
				return;
			}

			Player player = Main.player[NPC.target];
			if (authority && NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				step = 1;
				Begin(Hide, player);
				// two skeletal arms that float on their own, and the lantern they carry
				for (int side = -1; side <= 1; side += 2) {
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
						ModContent.ProjectileType<ElderHand>(), AttackDamage, 0f, Main.myPlayer, NPC.whoAmI, side);
				}
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
					ModContent.ProjectileType<ElderLanternBody>(), AttackDamage, 0f, Main.myPlayer, NPC.whoAmI);
			}
			if (authority && !SecondPhase && !IsDying && NPC.life < NPC.lifeMax * 0.5f) {
				NPC.ai[0] = 1f;
				step = 0;
				Begin(Rest, player);
			}
			if (lantern == Vector2.Zero) {
				return;
			}
			if (NPC.localAI[2] == 0f) {
				NPC.localAI[2] = 1f;
				BossAudio.Play(BossAudio.ElderWispIntro, NPC.Center);
			}
			if (SecondPhase && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				BossAudio.Play(BossAudio.ElderWispIntro with { Pitch = -0.1f }, NPC.Center);
				PhaseBurst();
			}

			Timer++;
			NPC.spriteDirection = player.Center.X < NPC.Center.X ? 1 : -1;
			// the specter is a dim shape behind its lantern; it only shows itself when it is not hiding
			NPC.localAI[3] = MathHelper.Lerp(NPC.localAI[3], Hidden ? 0.12f : 0.95f, 0.05f);
			if (!Hidden) Lighting.AddLight(NPC.Center, 0.12f, 0.28f, 0.3f);
			DarkAura();
			UpdateLantern(player);
			AttackFx(player);
			WhirlFx();

			if (IsDying) {
				Die();
				return;
			}
			bool done = Attack switch {
				Swing => Swinging(player),
				Skulls => Summoning(player),
				Rest => Resting(player),
				Breath => Breathing(player),
				Hands => HoverForHands(player),
				Charge => Charging(player),
				Whirl => Whirling(player),
				_ => Hiding(player),
			};
			if (done && authority) {
				Begin(Attack == Rest ? Next() : Rest, player);
			}
		}

		private int Next() => (SecondPhase ? Order2 : Order1)[step++ % (SecondPhase ? Order2 : Order1).Length];

		private int previous;

		private void Begin(int attack, Player player) {
			previous = Attack;
			NPC.ai[1] = attack;
			Timer = 0f;
			Aux = 0f;
			if (attack == Hide || attack == Hands) {
				// set down on the ground to one side of the player, never on top of them
				float x = player.Center.X + (Main.rand.NextBool() ? 300f : -300f);
				lantern = new Vector2(x, BossDraw.GroundY(new Vector2(x, player.Center.Y - 60f)) - 26f);
			}
			else {
				// the pickup starts from wherever the lantern really is, not from where it last lay on the ground
				lantern = LanternPos != Vector2.Zero ? LanternPos : player.Center;
			}
			mark = player.Center;
			NPC.netUpdate = true;
		}
	}
}

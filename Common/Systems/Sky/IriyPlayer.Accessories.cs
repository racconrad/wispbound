using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Common.Systems.Sky
{
	public partial class IriyPlayer
	{
		private int _staticSurgeTicks, _plumeCd, _tuningHits, _tuningCd, _featherCd, _choirCd, _prevAirDir, _wingGustCd, _dashTicks, _dashDelay, _dashDir, _dashTrail;
		private readonly System.Collections.Generic.HashSet<int> _dashHit = new();
		private int _dashTap;
		private bool _wasGrounded = true, _lowFuelBurstUsed;

		private void ResetAccessoryTimers() {
			_staticSurgeTicks = _plumeCd = _tuningHits = _tuningCd = _featherCd = _choirCd = _prevAirDir = _wingGustCd = _dashTicks = _dashDelay = _dashTap = 0;
			_dashHit.Clear();
			_wasGrounded = true; _lowFuelBurstUsed = false;
		}

		public void OnStaticReaction() {
			if (!FulminantPlume || _plumeCd > 0) return;
			_plumeCd = 60; _staticSurgeTicks = 240;
			if (Player.wingTimeMax > 0)
				Player.wingTime = Math.Min(Player.wingTimeMax, Player.wingTime + Player.wingTimeMax * 0.25f);
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item24 with { Pitch = 0.35f, Volume = 0.55f }, Player.Center);
				ResonanceVisualSystem.AddRing(Player.Center, Common.Resonance.Resonance.ColorFor(Mark.Static), 68f, pixel: true);
				for (int i = 0; i < 10; i++)
					Dust.NewDustPerfect(Player.Center, DustID.Electric, Main.rand.NextVector2Circular(3.2f, 3.2f)).noGravity = true;
			}
		}

		private void UpdateSkyAccessories(ResonancePlayer rp) {
			ReadDashTap();
			if (_plumeCd > 0) _plumeCd--;
			if (_tuningCd > 0) _tuningCd--;
			if (_featherCd > 0) _featherCd--;
			if (_choirCd > 0) _choirCd--;
			if (_wingGustCd > 0) _wingGustCd--;
			if (_staticSurgeTicks > 0) { _staticSurgeTicks--; Player.moveSpeed += 0.2f; }
			UpdateTwinChoir(rp);
			UpdateDownfeatherCloak();
			UpdateIriyWingsGust();
		}

		private void UpdateTwinChoir(ResonancePlayer rp) {
			if (!TwinChoirCharm) { _prevAirDir = 0; return; }
			if (Player.velocity.Y < -0.15f) { Player.moveSpeed += 0.15f; rp.reactionDamageMult += 0.15f; }
			else { Player.statDefense += 8; Player.endurance += 0.08f; }

			int curDir = Player.velocity.Y < -1.2f ? -1 : Player.velocity.Y > 1.2f ? 1 : 0;
			if (Player.whoAmI == Main.myPlayer && _choirCd <= 0 && curDir != 0 && _prevAirDir != 0 && curDir != _prevAirDir) {
				_choirCd = 150;
				if (curDir == 1) {
					Player.Heal(15); Player.velocity.Y -= 2.2f;
					if (!Main.dedServ) {
						SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f, Volume = 0.5f }, Player.Center);
						ResonanceVisualSystem.AddRing(Player.Center, new Color(255, 225, 110), 76f, pixel: true);
					}
				}
				else {
					int dmg = 70;
					foreach (NPC npc in Main.ActiveNPCs) {
						if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, Player.Center) > 200f * 200f) continue;
						Player.ApplyDamageToNPC(npc, dmg, 2f, npc.Center.X >= Player.Center.X ? 1 : -1, false, DamageClass.Generic);
						Common.Resonance.Resonance.Apply(npc, Mark.Static, Player.whoAmI, dmg);
					}
					if (!Main.dedServ) {
						SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.35f, Volume = 0.55f }, Player.Center);
						ResonanceVisualSystem.AddRing(Player.Center, new Color(175, 120, 255), 200f, pixel: true);
					}
				}
			}
			if (curDir != 0) _prevAirDir = curDir;
			else if (Player.velocity.Y == 0f) _prevAirDir = 0;
		}

		private const int DashLength = 14, DashCooldown = 70, DashDamage = 60;

		// Double-tapping a direction launches the dash; the cloak only needs the tap, not a button.
		private void ReadDashTap() {
			_dashTap = 0;
			if (Player.controlRight && Player.releaseRight && Player.doubleTapCardinalTimer[2] < 15) _dashTap = 1;
			else if (Player.controlLeft && Player.releaseLeft && Player.doubleTapCardinalTimer[3] < 15) _dashTap = -1;
		}

		// Movement runs after the equip hooks, so the dash speed is applied here to survive it.
		public override void PreUpdateMovement() {
			if (_dashTicks <= 0) return;
			Player.velocity.X = _dashDir * 14f;
			Player.velocity.Y *= 0.5f;
			Player.direction = _dashDir;
		}

		private void UpdateDownfeatherCloak() {
			if (!DownfeatherCloak || Player.whoAmI != Main.myPlayer) { _dashTicks = 0; return; }
			if (_dashDelay > 0) _dashDelay--;
			if (_dashTicks == 0 && _dashTap != 0 && _dashDelay == 0 && !Player.mount.Active) {
				_dashDir = _dashTap; _dashTicks = DashLength; _dashDelay = DashCooldown; _dashTrail = 0;
				_dashHit.Clear();
				Player.SetImmuneTimeForAllTypes(DashLength + 6);
				if (!Main.dedServ) {
					SoundEngine.PlaySound(SoundID.Item32 with { Pitch = 0.5f, Volume = 0.6f }, Player.Center);
					SoundEngine.PlaySound(SoundID.Item24 with { Pitch = 0.4f, Volume = 0.5f }, Player.Center);
					DashBurst(1f);
				}
			}
			if (_dashTicks <= 0) return;
			_dashTicks--;
			DashTrail();
			if (_dashTicks == 0 && !Main.dedServ) DashBurst(0.6f);
			if (_dashTicks % 2 == 0) {
				Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center + new Vector2(-_dashDir * 10f, Main.rand.NextFloat(-14f, 14f)),
					new Vector2(-_dashDir * 1.5f, Main.rand.NextFloat(-0.6f, 0.6f)), ModContent.ProjectileType<DownfeatherProj>(), DashDamage / 2, 1f, Player.whoAmI, 0f, Main.rand.NextFloat(MathHelper.TwoPi));
			}
			Rectangle body = Player.Hitbox; body.Inflate(10, 6);
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || !npc.Hitbox.Intersects(body) || !_dashHit.Add(npc.whoAmI)) continue;
				Player.ApplyDamageToNPC(npc, DashDamage, 6f, _dashDir, false, DamageClass.Generic);
				Common.Resonance.Resonance.Apply(npc, Mark.Haunt, Player.whoAmI, DashDamage);
			}
		}

		private static readonly Color DashSky = new(195, 240, 255), DashGold = new(255, 225, 150);

		// While the cloak carries the player: shadow copies of the body, a stream of light along the path and sparks off
		// the back. The feathers it drops (DownfeatherProj) hang where they were shed.
		private void DashTrail() {
			Player.armorEffectDrawShadow = true;
			if (Main.dedServ) return;
			Vector2 back = Player.Center + new Vector2(-_dashDir * 12f, 0f);
			new Common.Vfx.Kit.GlowParticle(back + Main.rand.NextVector2Circular(6f, 14f), new Vector2(-_dashDir * 1.5f, 0f), DashSky, 0.6f, 22).Emit();
			new Common.Vfx.Kit.SparkParticle(back, new Vector2(-_dashDir * Main.rand.NextFloat(3f, 7f), Main.rand.NextFloat(-1.5f, 1.5f)), DashGold, 0.6f, 14).Emit();
			if (_dashTicks % 3 == 0) new Common.Vfx.Kit.SmokeParticle(back, new Vector2(-_dashDir * 0.8f, -0.2f), DashSky * 0.5f, 0.5f, 1.2f, 26, 0.94f, -0.01f, true).Emit();
			Lighting.AddLight(Player.Center, DashSky.ToVector3() * 0.6f);
		}

		private void DashBurst(float power) {
			new Common.Vfx.Kit.RingParticle(Player.Center, DashSky, 8f, 70f * power, 16, 0f, new Vector2(0.6f, 1f)).Emit();
			for (int i = 0; i < 10; i++)
				new Common.Vfx.Kit.SparkParticle(Player.Center, Main.rand.NextVector2Circular(5f, 5f) * power, i % 3 == 0 ? DashGold : DashSky, 0.7f, 18).Emit();
		}

		private void UpdateIriyWingsGust() {
			bool grounded = Player.velocity.Y == 0f;
			if (grounded) _lowFuelBurstUsed = false;
			if (!IriyWings || Player.whoAmI != Main.myPlayer) { _wasGrounded = grounded; return; }
			bool takeoff = _wasGrounded && Player.controlJump && Player.velocity.Y < -1f;
			bool lowFuel = !_lowFuelBurstUsed && Player.wingTimeMax > 0 && Player.wingTime > 0f && Player.wingTime <= Player.wingTimeMax * 0.15f;
			_wasGrounded = grounded;
			if ((!takeoff && !lowFuel) || _wingGustCd > 0) return;
			_wingGustCd = 180;
			if (lowFuel) _lowFuelBurstUsed = true;
			Vector2 origin = Player.Bottom + new Vector2(0f, 44f);
			int dmg = 60;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, origin) > 144f * 144f) continue;
				Player.ApplyDamageToNPC(npc, dmg, 4f, npc.Center.X >= Player.Center.X ? 1 : -1, false, DamageClass.Generic);
				if (!npc.boss && npc.knockBackResist > 0f) npc.velocity.Y += 5.5f * npc.knockBackResist;
				Common.Resonance.Resonance.Apply(npc, Mark.Static, Player.whoAmI, dmg);
			}
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item32 with { Pitch = -0.15f, Volume = 0.6f }, origin);
				ResonanceVisualSystem.AddRing(origin, Common.Resonance.Resonance.ColorFor(Mark.Static), 144f, pixel: true);
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => TryApplyStaticTuning(target, damageDone);
		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!proj.minion && !proj.sentry) TryApplyStaticTuning(target, damageDone);
		}

		private void TryApplyStaticTuning(NPC target, int damageDone) {
			if (!StaticTuningFork || _tuningCd > 0 || Player.whoAmI != Main.myPlayer) return;
			if (Player.velocity.LengthSquared() < 12.25f || ++_tuningHits < 3) return;
			_tuningHits = 0; _tuningCd = 90;
			Common.Resonance.Resonance.Apply(target, Mark.Static, Player.whoAmI, damageDone);
			int arcDmg = 45, hits = 0;
			Color col = Common.Resonance.Resonance.ColorFor(Mark.Static);
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.whoAmI == target.whoAmI || !other.CanBeChasedBy() || Vector2.DistanceSquared(other.Center, target.Center) > 192f * 192f) continue;
				Player.ApplyDamageToNPC(other, arcDmg, 1f, other.Center.X >= target.Center.X ? 1 : -1, false, DamageClass.Generic);
				Common.Resonance.Resonance.Apply(other, Mark.Static, Player.whoAmI, arcDmg);
				if (!Main.dedServ) ResonanceVisualSystem.AddArc(target.Center, other.Center, col);
				if (++hits >= 3) break;
			}
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.4f, Volume = 0.5f }, target.Center);
				ResonanceVisualSystem.AddRing(target.Center, col, 56f, pixel: true);
			}
		}
	}
}

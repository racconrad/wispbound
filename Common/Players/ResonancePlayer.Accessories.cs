using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.Players
{
	public partial class ResonancePlayer
	{
		internal int prismRefractCd, echoCoreCd, echoReactionCount, catalystCd, catalystCharges, voidHeartSiphonCd, hollowCharges;
		private int _faeJumpBurstCd, _focusLockTimer, _focusRelockCd;
		private int _focusLockNpc = -1;

		internal bool ConsumeFaeJumpBurst() {
			if (_faeJumpBurstCd > 0) return false;
			_faeJumpBurstCd = 180;
			return true;
		}

		private void TickAccessories() {
			if (prismRefractCd > 0) prismRefractCd--;
			if (echoCoreCd > 0) echoCoreCd--;
			if (catalystCd > 0) catalystCd--;
			if (voidHeartSiphonCd > 0) voidHeartSiphonCd--;
			if (_faeJumpBurstCd > 0) _faeJumpBurstCd--;
			if (_focusRelockCd > 0) _focusRelockCd--;
			if (!voidHeartEquipped) hollowCharges = 0;
			if (!prismaticCatalystEquipped) catalystCharges = 0;
			if (!echoCoreEquipped) echoReactionCount = 0;

			if (!Main.dedServ && hollowCharges > 0 && Main.GameUpdateCount % 12 == 0) {
				float ang = Main.GameUpdateCount * 0.08f;
				for (int i = 0; i < hollowCharges; i++) {
					Vector2 pos = Player.Center + (ang + MathHelper.TwoPi * i / hollowCharges).ToRotationVector2() * 26f;
					VfxArt.SpawnDust(pos, Vector2.Zero, DustID.TintableDustLighted, Common.Resonance.Resonance.ColorFor(Mark.Void), 0.9f);
				}
			}
			if (!Main.dedServ && catalystCharges > 0 && Main.GameUpdateCount % 10 == 0) {
				Color[] cols = { Common.Resonance.Resonance.ColorFor(Mark.Shard), Common.Resonance.Resonance.ColorFor(Mark.Static), Common.Resonance.Resonance.ColorFor(Mark.Void) };
				float ang = -Main.GameUpdateCount * 0.1f;
				for (int i = 0; i < catalystCharges; i++) {
					Vector2 pos = Player.Center + (ang + MathHelper.TwoPi * i / catalystCharges).ToRotationVector2() * 32f;
					VfxArt.SpawnDust(pos, Vector2.Zero, DustID.TintableDustLighted, cols[i % 3], 1f);
				}
			}
			UpdateVoidFocus();
		}

		private void ResetAccessoryState() {
			prismRefractCd = echoCoreCd = echoReactionCount = catalystCd = catalystCharges = 0;
			voidHeartSiphonCd = hollowCharges = _faeJumpBurstCd = _focusRelockCd = _focusLockTimer = 0;
			_focusLockNpc = -1;
		}

		private void UpdateVoidFocus() {
			if (!voidFocusEquipped || Player.whoAmI != Main.myPlayer) { _focusLockNpc = -1; return; }
			if (_focusLockNpc >= 0) {
				NPC target = _focusLockNpc < Main.maxNPCs ? Main.npc[_focusLockNpc] : null;
				if (target == null || !target.active || !target.CanBeChasedBy() || ++_focusLockTimer > 300 ||
					Vector2.DistanceSquared(target.Center, Player.Center) > 720f * 720f) {
					_focusLockNpc = -1;
					_focusRelockCd = 45;
				}
				else if (!Main.dedServ && Main.GameUpdateCount % 4 == 0) {
					float r = Math.Max(target.width, target.height) * 0.55f + 10f;
					Vector2 p = target.Center + (Main.GameUpdateCount * 0.16f).ToRotationVector2() * r;
					VfxArt.SpawnDust(p, Vector2.Zero, DustID.TintableDustLighted, Common.Resonance.Resonance.ColorFor(Mark.Void), 1.15f);
				}
				return;
			}
			if (_focusRelockCd > 0) return;

			NPC best = null;
			float bestDist = 400f * 400f;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, Player.Center) > 640f * 640f) continue;
				float d = Vector2.DistanceSquared(npc.Center, Main.MouseWorld);
				if (d < bestDist) { bestDist = d; best = npc; }
			}
			if (best != null) {
				_focusLockNpc = best.whoAmI;
				_focusLockTimer = 0;
				if (!Main.dedServ) ResonanceVisualSystem.AddRing(best.Center, Common.Resonance.Resonance.ColorFor(Mark.Void), 42f);
			}
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => TryVoidFocusModify(target, ref modifiers);
		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (!proj.minion && !proj.sentry) TryVoidFocusModify(target, ref modifiers);
		}
		private void TryVoidFocusModify(NPC target, ref NPC.HitModifiers modifiers) {
			if (voidFocusEquipped && Player.whoAmI == Main.myPlayer && target.whoAmI == _focusLockNpc) modifiers.SourceDamage *= 1.2f;
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => TryVoidFocusPop(target, damageDone);
		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!proj.minion && !proj.sentry) TryVoidFocusPop(target, damageDone);
		}
		private void TryVoidFocusPop(NPC target, int damageDone) {
			if (!voidFocusEquipped || Player.whoAmI != Main.myPlayer || target.whoAmI != _focusLockNpc) return;
			_focusLockNpc = -1;
			_focusRelockCd = 180;
			Common.Resonance.Resonance.Apply(target, Mark.Void, Player.whoAmI, damageDone);
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.2f, Volume = 0.5f }, target.Center);
				ResonanceVisualSystem.AddRing(target.Center, Common.Resonance.Resonance.ColorFor(Mark.Void), 58f);
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (!voidHeartEquipped || hollowCharges <= 0 || Player.whoAmI != Main.myPlayer) return;
			if (info.Damage < Player.statLifeMax2 * 0.2f && Player.statLife > Player.statLifeMax2 * 0.35f) return;
			int spent = hollowCharges;
			hollowCharges = 0;
			Player.Heal(spent * 12);
			int dmg = (Main.hardMode ? 36 : 18) * spent;
			const float radius = 160f;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, Player.Center) > radius * radius) continue;
				int dir = npc.Center.X >= Player.Center.X ? 1 : -1;
				Player.ApplyDamageToNPC(npc, dmg, 6f, dir, false, DamageClass.Generic);
				Common.Resonance.Resonance.Apply(npc, Mark.Void, Player.whoAmI, dmg);
			}
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item103 with { Pitch = -0.25f, Volume = 0.7f }, Player.Center);
				ResonanceVisualSystem.AddRing(Player.Center, Common.Resonance.Resonance.ColorFor(Mark.Void), radius);
			}
		}
	}
}

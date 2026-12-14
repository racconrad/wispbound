using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Common.Systems.Fae
{
	public partial class FaeGrottoPlayer
	{
		private int _capglowCd, _capglowBoostTicks, _moonmossCharge, _amberCd, _amberTicks, _blightCd, _blightDefTicks, _prevDebuffCount;
		private int _amberNpc = -1;
		private bool _moonmossShield;

		private void ResetTrinketTimers() {
			_capglowCd = _capglowBoostTicks = _moonmossCharge = _amberCd = _amberTicks = _blightCd = _blightDefTicks = _prevDebuffCount = 0;
			_amberNpc = -1; _moonmossShield = false;
		}

		public override void PostUpdateEquips() {
			if (_capglowCd > 0) _capglowCd--;
			if (_capglowBoostTicks > 0) _capglowBoostTicks--;
			if (_amberCd > 0) _amberCd--;
			if (_amberTicks > 0 && --_amberTicks == 0) _amberNpc = -1;
			if (_blightCd > 0) _blightCd--;
			if (_blightDefTicks > 0) { _blightDefTicks--; Player.statDefense += 4; }

			if (CapglowCharm) {
				float g = _capglowBoostTicks > 0 ? 1.05f : 0.65f;
				Lighting.AddLight(Player.Center, 0.56f * g, 0.78f * g, 0.48f * g);
			}
			if (MoonmossLocket) {
				int need = Main.dayTime ? 600 : 420;
				if (!_moonmossShield && ++_moonmossCharge >= need) {
					_moonmossShield = true; _moonmossCharge = 0;
					if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item25 with { Pitch = 0.45f, Volume = 0.35f }, Player.Center);
				}
				if (_moonmossShield && !Main.dedServ && Main.GameUpdateCount % 8 == 0) {
					Vector2 pos = Player.Center + (Main.GameUpdateCount * 0.1f).ToRotationVector2() * 24f;
					Dust.NewDustPerfect(pos, DustID.SilverCoin, Vector2.Zero, 60, new Color(185, 240, 255), 0.9f).noGravity = true;
				}
			}
			else { _moonmossShield = false; _moonmossCharge = 0; }
		}

		public override void PostUpdateBuffs() {
			int debuffs = 0;
			bool tickDecay = BlightWard && ++_blightTick >= 3;
			if (tickDecay || !BlightWard) _blightTick = 0;
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int type = Player.buffType[i];
				if (type <= 0 || Player.buffTime[i] <= 0) continue;
				if (!Main.debuff[type] || Main.buffNoTimeDisplay[type] || BuffID.Sets.NurseCannotRemoveDebuff[type]) continue;
				debuffs++;
				if (tickDecay && Player.buffTime[i] > 2) Player.buffTime[i]--;
			}
			if (BlightWard && debuffs < _prevDebuffCount && _blightCd <= 0 && Player.whoAmI == Main.myPlayer) {
				_blightCd = 240; _blightDefTicks = 240;
				int dmg = Main.hardMode ? 32 : 18;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, Player.Center) > 144f * 144f) continue;
					Player.ApplyDamageToNPC(npc, dmg, 3f, npc.Center.X >= Player.Center.X ? 1 : -1, false, DamageClass.Generic);
					Common.Resonance.Resonance.Apply(npc, Mark.Spore, Player.whoAmI, dmg);
				}
				if (!Main.dedServ) {
					SoundEngine.PlaySound(SoundID.Item4 with { Pitch = -0.1f, Volume = 0.55f }, Player.Center);
					ResonanceVisualSystem.AddRing(Player.Center, Common.Resonance.Resonance.ColorFor(Mark.Spore), 144f);
				}
			}
			_prevDebuffCount = debuffs;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (!MoonmossLocket || !_moonmossShield) return;
			_moonmossShield = false;
			modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => {
				int block = Math.Min(20, Math.Max(1, info.Damage / 4));
				info.Damage = Math.Max(1, info.Damage - block);
			};
			if (Player.whoAmI != Main.myPlayer) return;
			Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + 20);
			Player.ManaEffect(20);
			int dmg = Main.hardMode ? 20 : 12;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.CanBeChasedBy() && Vector2.DistanceSquared(npc.Center, Player.Center) <= 128f * 128f)
					Common.Resonance.Resonance.Apply(npc, Mark.Haunt, Player.whoAmI, dmg);
			}
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.25f, Volume = 0.55f }, Player.Center);
				ResonanceVisualSystem.AddRing(Player.Center, Common.Resonance.Resonance.ColorFor(Mark.Haunt), 128f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Player.whoAmI != Main.myPlayer) return;
			ResonanceGlobalNPC rg = target.GetGlobalNPC<ResonanceGlobalNPC>();

			if (CapglowCharm && _capglowCd <= 0 && (target.HasBuff(BuffID.Poisoned) || target.HasBuff(BuffID.Venom) || rg.HasMark(Mark.Spore))) {
				_capglowCd = 180; _capglowBoostTicks = 240;
				Player.Heal(4);
				foreach (NPC other in Main.ActiveNPCs) {
					if (other.whoAmI == target.whoAmI || !other.CanBeChasedBy() || Vector2.DistanceSquared(other.Center, target.Center) > 112f * 112f) continue;
					Common.Resonance.Resonance.Apply(other, Mark.Spore, Player.whoAmI, Math.Max(1, damageDone / 2));
					if (!Main.dedServ) ResonanceVisualSystem.AddArc(target.Center, other.Center, Common.Resonance.Resonance.ColorFor(Mark.Spore));
					break;
				}
				if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item25 with { Pitch = 0.35f, Volume = 0.4f }, target.Center);
			}
			if (AmberAmulet) {
				if (_amberTicks > 0 && target.whoAmI == _amberNpc) {
					_amberTicks = 0; _amberNpc = -1;
					int shatter = Main.hardMode ? 40 : 24;
					Player.ApplyDamageToNPC(target, shatter, 3f, target.Center.X >= Player.Center.X ? 1 : -1, false, DamageClass.Generic);
					if (!Main.dedServ) {
						SoundEngine.PlaySound(SoundID.Item27 with { Pitch = 0.1f, Volume = 0.6f }, target.Center);
						ResonanceVisualSystem.AddRing(target.Center, new Color(255, 190, 75), 64f);
					}
				}
				else if (_amberCd <= 0 && (IsSlowed(target) || rg.HasMark(Mark.Shard))) {
					_amberCd = 210; _amberNpc = target.whoAmI; _amberTicks = 120;
					if (!target.boss) target.AddBuff(BuffID.Slow, 120);
					Common.Resonance.Resonance.Apply(target, Mark.Shard, Player.whoAmI, damageDone);
					if (!Main.dedServ) ResonanceVisualSystem.AddRing(target.Center, new Color(255, 180, 60), 42f);
				}
			}
		}

		private static bool IsSlowed(NPC npc) =>
			npc.HasBuff(BuffID.Slow) || npc.HasBuff(BuffID.Chilled) || npc.HasBuff(BuffID.Webbed) ||
			npc.HasBuff(BuffID.Slimed) || npc.HasBuff(BuffID.Frozen) || npc.HasBuff(BuffID.Frostburn) || npc.HasBuff(BuffID.Frostburn2);
	}
}

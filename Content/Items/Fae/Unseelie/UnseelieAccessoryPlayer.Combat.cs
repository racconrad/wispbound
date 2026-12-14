using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Fae;

namespace Wispbound.Content.Items.Fae.Unseelie;

public partial class UnseelieAccessoryPlayer
{
	private void UpdateHexStitch() {
		if (_stitchTicks > 0) {
			_stitchTicks--;
			NPC a = ValidNpc(_stitchA), b = ValidNpc(_stitchB);
			if (a == null || b == null || Vector2.DistanceSquared(a.Center, b.Center) > 320f * 320f) {
				_stitchTicks = 0; _stitchA = _stitchB = -1;
			}
			else if (!Main.dedServ && Main.GameUpdateCount % 10 == 0)
				ResonanceVisualSystem.AddArc(a.Center, b.Center, Common.Resonance.Resonance.ColorFor(Mark.Haunt));
		}
		if (_hexPinTicks > 0 && --_hexPinTicks == 0) {
			NPC pinned = ValidNpc(_hexPinNpc);
			_hexPinNpc = -1;
			if (pinned != null && Player.whoAmI == Main.myPlayer) {
				int popDmg = Main.hardMode ? 45 : 25;
				int dir = pinned.Center.X >= Player.Center.X ? 1 : -1;
				Player.ApplyDamageToNPC(pinned, popDmg, 2f, dir, false, DamageClass.Generic);
				Common.Resonance.Resonance.Apply(pinned, Mark.Haunt, Player.whoAmI, popDmg);
				if (!Main.dedServ) {
					SoundEngine.PlaySound(SoundID.Item27 with { Pitch = 0.35f, Volume = 0.55f }, pinned.Center);
					ResonanceVisualSystem.AddRing(pinned.Center, Common.Resonance.Resonance.ColorFor(Mark.Haunt), 48f);
				}
			}
		}
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		if (shroudVeil && _shroudReady) { modifiers.SetCrit(); modifiers.CritDamage += 0.25f; }
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Player.whoAmI != Main.myPlayer) return;
		if (shroudVeil && _shroudReady) {
			_shroudReady = false;
			_shroudCd = 300;
			_shroudDashTicks = 90;
			Common.Resonance.Resonance.Apply(target, Mark.Haunt, Player.whoAmI, damageDone);
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.25f, Volume = 0.55f }, target.Center);
				ResonanceVisualSystem.AddRing(target.Center, Common.Resonance.Resonance.ColorFor(Mark.Haunt), 64f);
			}
		}
		HandleHexedThimbleHit(target, hit, damageDone);
		HandleSanguineLocketHit(target, hit, damageDone);
	}

	private void HandleHexedThimbleHit(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!hexedThimble) return;
		if (_stitchTicks > 0 && _stitchEchoCd <= 0 && (target.whoAmI == _stitchA || target.whoAmI == _stitchB)) {
			NPC partner = ValidNpc(target.whoAmI == _stitchA ? _stitchB : _stitchA);
			if (partner != null) {
				_stitchEchoCd = 15;
				int echo = Math.Clamp((int)(damageDone * 0.25f), 1, Main.hardMode ? 65 : 40);
				Player.ApplyDamageToNPC(partner, echo, 0f, partner.Center.X >= target.Center.X ? 1 : -1, false, DamageClass.Generic);
			}
		}
		if (!hit.Crit || _hexCd > 0 || ++_hexCrits < 5) return;
		_hexCrits = 0; _hexCd = 180;
		target.AddBuff(ModContent.BuffType<MisfortuneDebuff>(), 360);
		Common.Resonance.Resonance.Apply(target, Mark.Haunt, Player.whoAmI, damageDone);
		NPC other = FindNearestOther(target, 224f);
		if (other != null) {
			_stitchA = target.whoAmI; _stitchB = other.whoAmI; _stitchTicks = 240;
			other.AddBuff(ModContent.BuffType<MisfortuneDebuff>(), 360);
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.4f, Volume = 0.5f }, target.Center);
				ResonanceVisualSystem.AddArc(target.Center, other.Center, Common.Resonance.Resonance.ColorFor(Mark.Haunt));
			}
		}
		else {
			_hexPinNpc = target.whoAmI; _hexPinTicks = 180;
			if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.2f, Volume = 0.45f }, target.Center);
		}
	}

	private void HandleSanguineLocketHit(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!sanguineLocket || target.immortal || target.type == NPCID.TargetDummy) return;
		bool meleeOrSummon = hit.DamageType.CountsAsClass(DamageClass.Melee) || hit.DamageType.CountsAsClass(DamageClass.Summon);
		bool killTrigger = target.life <= 0 && _siphonKillCd <= 0;
		bool streakTrigger = meleeOrSummon && _siphonHitCd <= 0 && ++_siphonHits >= 6;
		if (!killTrigger && !streakTrigger) return;
		if (killTrigger) _siphonKillCd = 90;
		if (streakTrigger) { _siphonHits = 0; _siphonHitCd = 150; }
		_bloodlustTicks = 180;
		Player.Heal(5);
		if (target.active && target.life > 0) Common.Resonance.Resonance.Apply(target, Mark.Haunt, Player.whoAmI, damageDone);
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item103 with { Pitch = 0.35f, Volume = 0.45f }, Player.Center);
			ResonanceVisualSystem.AddArc(target.Center, Player.Center, new Color(220, 40, 65));
		}
	}

	public override void OnHurt(Player.HurtInfo info) {
		if (!marshLanternCharm || _marshCd > 0 || Player.whoAmI != Main.myPlayer) return;
		_marshCd = 480; _marshSpeedTicks = 180;
		int dmg = Main.hardMode ? 22 : 12;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.CanBeChasedBy() || Vector2.DistanceSquared(npc.Center, Player.Center) > 224f * 224f) continue;
			if (!npc.boss) npc.AddBuff(BuffID.Confused, 150);
			Common.Resonance.Resonance.Apply(npc, Mark.Spore, Player.whoAmI, dmg);
		}
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.Item25 with { Pitch = -0.15f, Volume = 0.55f }, Player.Center);
			ResonanceVisualSystem.AddRing(Player.Center, Common.Resonance.Resonance.ColorFor(Mark.Spore), 224f);
		}
	}

	private static NPC ValidNpc(int idx) => idx >= 0 && idx < Main.maxNPCs && Main.npc[idx].active && Main.npc[idx].CanBeChasedBy() ? Main.npc[idx] : null;

	private static NPC FindNearestOther(NPC origin, float maxRange) {
		NPC best = null;
		float bestSq = maxRange * maxRange;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.whoAmI == origin.whoAmI || !npc.CanBeChasedBy()) continue;
			float d = Vector2.DistanceSquared(npc.Center, origin.Center);
			if (d < bestSq) { bestSq = d; best = npc; }
		}
		return best;
	}
}
